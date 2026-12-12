using Sem1_Neupauer.Models;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Sem1_Neupauer.Managers
{
    public class MainManager
    {
        private KdTree.KdTree<KDGPSNode> kdTree;
        private QuadTree.QuadTree<QuadGPSNode, double> quadTree;
        private QuadWithKDTree.QuadWithKDTree<QKDGPSNode, double> qkdTree;
        private GeneratorManager generatorManager;
        private TreeType activeTreeType;
        private List<POI> lastUsedItems = new List<POI>();
        private const int MaxDepth = 30;
        public MainManager()
        {
            generatorManager = new GeneratorManager();
        }

        public void InitializeTree(TreeType treeType)
        {
            switch (treeType)
            {
                case TreeType.KDTree:
                    kdTree = new KdTree.KdTree<KDGPSNode>(2);
                    break;
                case TreeType.QuadTree:
                    quadTree = new QuadTree.QuadTree<QuadGPSNode, double>(new QuadTree.RangeKey<double>(-180, 180), new QuadTree.RangeKey<double>(-90, 90), MaxDepth);
                    break;
                case TreeType.QuadWithKDTree:
                    qkdTree = new QuadWithKDTree.QuadWithKDTree<QKDGPSNode, double>(new QuadWithKDTree.RangeKey<double>(-180, 180), new QuadWithKDTree.RangeKey<double>(-90, 90), MaxDepth);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(treeType));
            }

            activeTreeType = treeType;
        }

        public List<POI> GenerateAndInsertItems(int number)
        {
            List<POI> list = generatorManager.GetGeneratedPOIs(number);
            foreach (POI item in list)
            {
                InsertIntoTree(item);
            }

            lastUsedItems = list;
            return list;
        }

        public POI Insert(string name, string description, string address, GPSPosition position)
        {
            ControlInput(name, position);
            if (description == null)
            {
                description = string.Empty;
            }

            if (address == null)
            {
                address = string.Empty;
            }

            long timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            generatorManager.IdCounter++;
            POI poi = new POI(generatorManager.IdCounter, name.Trim(), description, address, new GPSPosition(position), timestamp, 0);
            InsertIntoTree(poi);
            return poi;
        }

        public void Update(string name, string description, string address, GPSPosition position, int index)
        {
            ControlInput(name, position);
            if (description == null)
            {
                description = string.Empty;
            }

            if (address == null)
            {
                address = string.Empty;
            }

            POI original = lastUsedItems[index];
            long timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            bool positionChanged = original.Position.Latitude != position.Latitude || original.Position.Longitude != position.Longitude;
            if (positionChanged)
            {
                POI replacement = new POI(original.Id, name.Trim(), description, address, new GPSPosition(position), original.CreatedAt, timestamp);
                InsertIntoTree(replacement);
                original.IsActive = false;
                original.UpdatedAt = timestamp;
                lastUsedItems[index] = replacement;
            }
            else
            {
                original.Name = name.Trim();
                original.Description = description;
                original.Address = address;
                original.UpdatedAt = timestamp;
            }
        }

        public void Delete(int index)
        {
            POI poi = lastUsedItems[index];
            poi.IsActive = false;
            poi.UpdatedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }

        public List<POI> GetAllItems()
        {
            List<POI> list = new List<POI>();
            switch (activeTreeType)
            {
                case TreeType.KDTree:
                    List<KDGPSNode> kdNodes = kdTree.GetAllItems();
                    foreach (KDGPSNode item in kdNodes)
                    {
                        if (item.POI.IsActive)
                        {
                            list.Add(item.POI);
                        }
                    }

                    break;
                case TreeType.QuadTree:
                    List<QuadGPSNode> quadNodes = quadTree.GetAllItems();
                    foreach (QuadGPSNode item in quadNodes)
                    {
                        if (item.POI.IsActive)
                        {
                            list.Add(item.POI);
                        }
                    }

                    break;
                case TreeType.QuadWithKDTree:
                    List<QKDGPSNode> qkdNodes = qkdTree.GetAllItems();
                    foreach (QKDGPSNode item in qkdNodes)
                    {
                        if (item.POI.IsActive)
                        {
                            list.Add(item.POI);
                        }
                    }

                    break;
                default:
                    throw new InvalidOperationException("Unknown active tree.");
            }

            lastUsedItems = list;
            return list;
        }

        public List<POI> FindByGPS(GPSPosition position)
        {
            List<POI> list = FindInRectangle(position, position);
            lastUsedItems = list;
            return list;
        }

        public List<POI> FindByName(string name, GPSPosition position1, GPSPosition position2)
        {
            GPSPosition lowerBound = new GPSPosition(Math.Min(position1.Latitude, position2.Latitude), Math.Min(position1.Longitude, position2.Longitude));
            GPSPosition upperBound = new GPSPosition(Math.Max(position1.Latitude, position2.Latitude), Math.Max(position1.Longitude, position2.Longitude));
            List<POI> list = FindInRectangle(lowerBound, upperBound);
            List<POI> list2 = new List<POI>();
            foreach (POI item in list)
            {
                if (item.Name.Contains(name,StringComparison.OrdinalIgnoreCase))
                {
                    list2.Add(item);
                }
            }

            lastUsedItems = list2;
            return list2;
        }

        public List<POI> FindInRadius(GPSPosition center, double radius)
        {
            if (radius <= 0)
            {
                return FindByGPS(center);
            }

            double radiusY = radius / 111000.0;

            double latitudeRadians = center.Latitude * Math.PI / 180;
            double radiusX = radiusY / Math.Cos(latitudeRadians);

            GPSPosition lowerBound = new GPSPosition(Math.Max(-90, center.Latitude - radiusY), Math.Max(-180, center.Longitude - radiusX));
            GPSPosition upperBound = new GPSPosition(Math.Min(90, center.Latitude + radiusY), Math.Min(180, center.Longitude + radiusX));
            List<POI> candidates = FindInRectangle(lowerBound, upperBound);

            List<POI> result = new List<POI>();

            foreach (POI poi in candidates)
            {
                double dx = (poi.Position.Longitude - center.Longitude)
                            / radiusX;

                double dy = (poi.Position.Latitude - center.Latitude)
                            / radiusY;

                if (dx * dx + dy * dy <= 1)
                {
                    result.Add(poi);
                }
            }

            lastUsedItems = result;
            return result;
        }

        private List<POI> FindInRectangle(GPSPosition lowerBound, GPSPosition upperBound)
        {
            List<POI> list = new List<POI>();
            switch (activeTreeType)
            {
                case TreeType.KDTree:
                    List<KDGPSNode> kdNodes = kdTree.IntervalFind(new KDGPSNode(lowerBound), new KDGPSNode(upperBound));
                    foreach (KDGPSNode item in kdNodes)
                    {
                        if (item.POI.IsActive)
                        {
                            list.Add(item.POI);
                        }
                    }

                    break;
                case TreeType.QuadTree:
                    List<QuadGPSNode> quadNodes = quadTree.IntervalFind(new QuadGPSNode(lowerBound), new QuadGPSNode(upperBound));
                    foreach (QuadGPSNode item in quadNodes)
                    {
                        if (item.POI.IsActive)
                        {
                            list.Add(item.POI);
                        }
                    }

                    break;
                case TreeType.QuadWithKDTree:
                    List<QKDGPSNode> qkdNodes = qkdTree.IntervalFind(new QKDGPSNode(lowerBound), new QKDGPSNode(upperBound));
                    foreach (QKDGPSNode item in qkdNodes)
                    {
                        if (item.POI.IsActive)
                        {
                            list.Add(item.POI);
                        }
                    }

                    break;
                default:
                    throw new InvalidOperationException("Unknown active tree.");
            }

            return list;
        }

        public void Save(string filePath)
        {
            // Pri ulozeni zachovame zoznam aktualne zobrazenych bodov.
            List<POI> previousItems = lastUsedItems;
            List<POI> list = GetAllItems();
            lastUsedItems = previousItems;
            using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.WriteLine("id;name;description;lat;lon;address;created_at;updated_at");
                foreach (POI item in list)
                {
                    writer.WriteLine(item.Id.ToString(CultureInfo.InvariantCulture) + ";" + QuoteCsvField(item.Name) + ";" + QuoteCsvField(item.Description) + ";" + item.Position.Latitude.ToString("F6", CultureInfo.InvariantCulture) + ";" + item.Position.Longitude.ToString("F6", CultureInfo.InvariantCulture) + ";" + QuoteCsvField(item.Address) + ";" + item.CreatedAt.ToString(CultureInfo.InvariantCulture) + ";" + item.UpdatedAt.ToString(CultureInfo.InvariantCulture));
                }
            }
        }

        private string QuoteCsvField(string value)
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        public void Load(string filePath)
        {
            List<POI> list = new List<POI>();
            int highestId = 0;
            using (TextFieldParser reader = new TextFieldParser(filePath, Encoding.UTF8))
            {
                reader.SetDelimiters(";");
                reader.HasFieldsEnclosedInQuotes = true;
                reader.TrimWhiteSpace = false;
                string[] header = reader.ReadFields();
                if (header == null || string.Join(";", header) != "id;name;description;lat;lon;address;created_at;updated_at")
                {
                    throw new FormatException("Nesprávna hlavička CSV súboru.");
                }

                while (!reader.EndOfData)
                {
                    string[] fields = reader.ReadFields();
                    POI poi = ReadPOI(fields);
                    list.Add(poi);
                    if (poi.Id > highestId)
                    {
                        highestId = poi.Id;
                    }
                }
            }

            switch (activeTreeType)
            {
                case TreeType.KDTree:
                    kdTree.Root = null;
                    break;
                case TreeType.QuadTree:
                    quadTree.Root = new QuadTree.QuadNode<QuadGPSNode, double>(quadTree.Root.XRange, quadTree.Root.YRange);
                    break;
                case TreeType.QuadWithKDTree:
                    qkdTree.Root = new QuadWithKDTree.QuadWithKDNode<QKDGPSNode, double>(qkdTree.Root.XRange, qkdTree.Root.YRange);
                    break;
            }

            foreach (POI item in list)
            {
                InsertIntoTree(item);
            }

            generatorManager.IdCounter = highestId;
            lastUsedItems = list;
        }

        private POI ReadPOI(string[] fields)
        {
            if (fields == null || fields.Length != 8)
            {
                throw new FormatException("Každý záznam musí mať 8 údajov.");
            }

            int id = int.Parse(fields[0], CultureInfo.InvariantCulture);
            if (id <= 0)
            {
                throw new FormatException("ID musí byť kladné.");
            }

            double latitude = double.Parse(fields[3], CultureInfo.InvariantCulture);
            double longitude = double.Parse(fields[4], CultureInfo.InvariantCulture);
            ControlInputGPS(latitude, longitude);
            GPSPosition position = new GPSPosition(latitude, longitude);
            ControlInput(fields[1], position);
            long createdAt = long.Parse(fields[6], CultureInfo.InvariantCulture);
            long updatedAt = long.Parse(fields[7], CultureInfo.InvariantCulture);
            long minTimestamp = DateTimeOffset.MinValue.ToUnixTimeMilliseconds();
            long maxTimestamp = DateTimeOffset.MaxValue.ToUnixTimeMilliseconds();
            if (createdAt < minTimestamp || createdAt > maxTimestamp)
            {
                throw new FormatException("Dátum vytvorenia je mimo povoleného rozsahu.");
            }

            if (updatedAt != 0)
            {
                if (updatedAt < minTimestamp || updatedAt > maxTimestamp)
                {
                    throw new FormatException("Dátum úpravy je mimo povoleného rozsahu.");
                }

                if (updatedAt < createdAt)
                {
                    throw new FormatException("Úprava nemôže byť pred vytvorením POI.");
                }
            }

            return new POI(id, fields[1], fields[2], fields[5], position, createdAt, updatedAt);
        }

        private void InsertIntoTree(POI poi)
        {
            switch (activeTreeType)
            {
                case TreeType.KDTree:
                    kdTree.Insert(new KDGPSNode(poi));
                    break;
                case TreeType.QuadTree:
                    quadTree.Insert(new QuadGPSNode(poi));
                    break;
                case TreeType.QuadWithKDTree:
                    qkdTree.Insert(new QKDGPSNode(poi));
                    break;
                default:
                    throw new InvalidOperationException("Unknown active tree.");
            }
        }

        private void ControlInput(string name, GPSPosition position)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Názov bodu je povinný.");
            }

            if (position == null)
            {
                throw new ArgumentException("GPS pozícia je povinná.");
            }

            ControlInputGPS(position.Latitude, position.Longitude);
        }

        private void ControlInputGPS(double latitude, double longitude)
        {
            if (double.IsNaN(latitude) || double.IsInfinity(latitude) || latitude < -90 || latitude > 90)
            {
                throw new ArgumentException("Zemepisná šírka musí byť od -90 do 90.");
            }

            if (double.IsNaN(longitude) || double.IsInfinity(longitude) || longitude < -180 || longitude > 180)
            {
                throw new ArgumentException("Zemepisná dĺžka musí byť od -180 do 180.");
            }
        }
    }
}
