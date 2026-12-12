using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Navigation;
using System.Xml.Linq;
using KdTree;
using NeupauerPeterAus2.Models;


namespace NeupauerPeterAus2.Managers
{
    public class MainManager
    {
        private KdTree<KdGPSNode> treeOfProperties;
        private KdTree<KdGPSNode> treeOfParcels;
        private KdTree<KdGPSNode> treeOfMixPP;
        private List<KdGPSNode> lastUsedNodesToRemove = [];
        private List<KdGPSNode> lastUsedNodesToUpdate = [];

        private GeneratorManager generatorManager;


        public MainManager()
        {
            treeOfProperties = new KdTree<KdGPSNode>(2);
            treeOfParcels = new KdTree<KdGPSNode>(2);
            treeOfMixPP = new KdTree<KdGPSNode>(2);
            generatorManager = new GeneratorManager();
        }

        public List<KdGPSNode> GenerateAndInsertItems(int numberParcels, int numberProperties, int percentage)
        {
            List<KdGPSNode> kdGPSNodesParcels = generatorManager.GetGeneratedParcels(numberParcels);
            List<KdGPSNode> kdGPSNodesProperties = generatorManager.GetGeneratedProperties(numberProperties, percentage, kdGPSNodesParcels);
            treeOfMixPP.Root = null; ;
            treeOfParcels.Root = null;
            treeOfProperties.Root = null;
            foreach (KdGPSNode item in kdGPSNodesParcels)
            {
                treeOfParcels.Insert(item);
                treeOfMixPP.Insert(item);
            }

            foreach (KdGPSNode item in kdGPSNodesProperties)
            {
                treeOfProperties.Insert(item);
                treeOfMixPP.Insert(item);
            }
            kdGPSNodesParcels.AddRange(kdGPSNodesProperties);
            return kdGPSNodesParcels;
        }

        public List<KdGPSNode> FindByGPS(string gps, bool isParcel)
        {
            GPSPosition gpsPosition = ParseToGpsPostion(gps);
            lastUsedNodesToUpdate = [];
            if (isParcel)
            {
                lastUsedNodesToUpdate = treeOfParcels.Find(new KdGPSNode(gpsPosition, 0, null));
            }
            else
            {
                lastUsedNodesToUpdate = treeOfProperties.Find(new KdGPSNode(gpsPosition, 0, null));
            }
            return lastUsedNodesToUpdate;
        }
        public List<KdGPSNode> FindAllByGPSs(string gps1, string gps2)
        {
            GPSPosition gpsPosition1 = ParseToGpsPostion(gps1);
            GPSPosition gpsPosition2 = ParseToGpsPostion(gps2);
            KdGPSNode k = new KdGPSNode(gpsPosition1, 0, null);
            KdGPSNode kk = new KdGPSNode(gpsPosition2, 0, null);
            List<KdGPSNode> list = treeOfMixPP.Find(k);
            list.AddRange(treeOfMixPP.Find(kk));
            List<KdGPSNode> unigueList = [];
            foreach (KdGPSNode node in list)
            {
                if (node.EqualTo(k) || node.EqualTo(kk))
                {
                    if (!node.BaseContainer.isProcessed)
                    {
                        unigueList.Add(node);
                        node.BaseContainer.isProcessed = true;
                    }
                    else
                    {
                        node.BaseContainer.isProcessed = false;
                    }
                }
            }

            return unigueList;
        }


        private GPSPosition ParseToGpsPostion(string gps)
        {
            string[] gpss = gps.Split(';');

            string widthPart = gpss[0].Trim();
            char width = widthPart[0];
            double widthPosition = double.Parse(widthPart.Substring(1).Trim().Replace(',', '.'), CultureInfo.InvariantCulture);

            string lengthPart = gpss[1].Trim();
            char length = lengthPart[0];
            double lengthPosition = double.Parse(lengthPart.Substring(1).Trim().Replace(',', '.'), CultureInfo.InvariantCulture);

            return new GPSPosition(width, widthPosition, length, lengthPosition);
        }

        private GPSPosition ParseToGpsPostion2(string gps1)
        {
            string[] gpss = gps1.Split(';');

            double value1 = double.Parse(gpss[0].Replace(',', '.'), CultureInfo.InvariantCulture);
            char character1, character2;
            if (value1 < 0)
            {
                character1 = 'S';
            }
            else
            {
                character1 = 'N';
            }

            double value2 = double.Parse(gpss[1].Replace(',', '.'), CultureInfo.InvariantCulture);
            if (value2 < 0)
            {
                character2 = 'W';
            }
            else
            {
                character2 = 'E';
            }
            value1 = Math.Abs(value1);
            value2 = Math.Abs(value2);

            return new GPSPosition(character1, value1, character2, value2);
        }


        public List<KdGPSNode> FindItemToRemove(string gps, bool isParcel)
        {
            GPSPosition gpsPosition = ParseToGpsPostion(gps);
            if (isParcel)
            {
                lastUsedNodesToRemove = treeOfParcels.Find(new KdGPSNode(gpsPosition, 0, null));
            }
            else
            {
                lastUsedNodesToRemove = treeOfProperties.Find(new KdGPSNode(gpsPosition, 0, null));

            }
            return lastUsedNodesToRemove;
        }
        public bool Detele(int index)
        {
            bool result = false;
            if (index < 0 || index > lastUsedNodesToRemove.Count - 1)
                return false;
            KdGPSNode itemToRemove = lastUsedNodesToRemove[index];
            KdGPSNode itemToRemove2;
            if (itemToRemove.Id % 2 == 0)
            {
                itemToRemove2 = new KdGPSNode(itemToRemove.BaseContainer.GPSPosition1, itemToRemove.Id - 1, itemToRemove.BaseContainer);
            }
            else
            {
                itemToRemove2 = new KdGPSNode(itemToRemove.BaseContainer.GPSPosition2, itemToRemove.Id + 1, itemToRemove.BaseContainer);
            }
            for (int i = 0; i < 2; i++)
            {
                itemToRemove = i == 0 ? itemToRemove : itemToRemove2;
                result = treeOfMixPP.Delete(itemToRemove);
                if (result)
                {
                    if (itemToRemove.BaseContainer.IsProperty)
                    {
                        result = treeOfProperties.Delete(itemToRemove);
                    }
                    else
                    {
                        result = treeOfParcels.Delete(itemToRemove);
                        
                    }
                    itemToRemove.BaseContainer = null;
                }
            }
            lastUsedNodesToRemove = [];
            return result;
        }

        public List<KdGPSNode> GetAllItems()
        {
            List<KdGPSNode> list = treeOfMixPP.GetAllItems();
            List<KdGPSNode> list2 = [];
            foreach (KdGPSNode item in list)
            {
                if (!item.BaseContainer.isProcessed)
                {
                    list2.Add(item);
                    item.BaseContainer.isProcessed = true;
                }
                else
                {
                    item.BaseContainer.isProcessed = false;

                }
            }
            return list2;
        }

        public List<KdGPSNode> GetEverything()
        {
            return treeOfMixPP.GetAllItems();
        }

        public void Insert(string gps1, string gps2, int number, string desc, bool isParcel)
        {
            GPSPosition gpsposition1 = ParseToGpsPostion(gps1);
            GPSPosition gpsposition2 = ParseToGpsPostion(gps2);
            if (isParcel)
            {

                Parcel parcel = new Parcel(number, desc, gpsposition1, gpsposition2, false);
                generatorManager.IdCounter++;
                KdGPSNode kdGPSNode1 = new KdGPSNode(parcel.GPSPosition1, generatorManager.IdCounter, parcel);
                treeOfParcels.Insert(kdGPSNode1);
                treeOfMixPP.Insert(kdGPSNode1);
                generatorManager.IdCounter++;
                KdGPSNode kdGPSNode2 = new KdGPSNode(parcel.GPSPosition2, generatorManager.IdCounter, parcel);
                treeOfParcels.Insert(kdGPSNode2);
                treeOfMixPP.Insert(kdGPSNode2);
                List<KdGPSNode> list = FindByGPS(gps1, !isParcel);
                list.AddRange(FindByGPS(gps2, !isParcel));

                foreach (KdGPSNode node in list)
                {
                    if (node.EqualTo(kdGPSNode1) && node.EqualTo(kdGPSNode2))
                    {
                        if (!node.BaseContainer.isProcessed)
                        {
                            parcel.Properties.Add(node.BaseContainer as Property);
                            parcel.Properties[parcel.Properties.Count - 1].Parcels.Add(parcel);
                            node.BaseContainer.isProcessed = true;
                            continue;
                        }
                        else
                        {
                            node.BaseContainer.isProcessed = false;
                            continue;

                        }
                    }
                    parcel.Properties.Add(node.BaseContainer as Property);
                    parcel.Properties[parcel.Properties.Count - 1].Parcels.Add(parcel);
                }
            }
            else
            {
                Property property = new Property(number, desc, gpsposition1, gpsposition2, true);
                generatorManager.IdCounter++;
                KdGPSNode kdGPSNode1 = new KdGPSNode(property.GPSPosition1, generatorManager.IdCounter, property);
                treeOfProperties.Insert(kdGPSNode1);
                treeOfMixPP.Insert(kdGPSNode1);
                generatorManager.IdCounter++;
                KdGPSNode kdGPSNode2 = new KdGPSNode(property.GPSPosition2, generatorManager.IdCounter, property);
                treeOfProperties.Insert(kdGPSNode2);
                treeOfMixPP.Insert(kdGPSNode2);
                List<KdGPSNode> list = FindByGPS(gps1, !isParcel);
                list.AddRange(FindByGPS(gps2, !isParcel));
                foreach (KdGPSNode node in list)
                {
                    if (node.EqualTo(kdGPSNode1) && node.EqualTo(kdGPSNode2))
                    {
                        if (!node.BaseContainer.isProcessed)
                        {
                            property.Parcels.Add(node.BaseContainer as Parcel);
                            property.Parcels[property.Parcels.Count - 1].Properties.Add(property);
                            node.BaseContainer.isProcessed = true;
                            continue;
                        }
                        else
                        {
                            node.BaseContainer.isProcessed = false;
                            continue;

                        }
                    }
                    property.Parcels.Add(node.BaseContainer as Parcel);
                    property.Parcels[property.Parcels.Count - 1].Properties.Add(property);
                }
            }
        }

        public void Update(string gps1, string gps2, int number, string desc, bool isParcel, int index)
        {
            KdGPSNode itemToChange;
            KdGPSNode itemToChange2;
            if (index < 0 || index > lastUsedNodesToUpdate.Count - 1)
                return;
            if (lastUsedNodesToUpdate[index].Id % 2 == 0)
            {
                itemToChange2 = lastUsedNodesToUpdate[index];
                itemToChange = new KdGPSNode(itemToChange2.BaseContainer.GPSPosition1, itemToChange2.Id - 1, itemToChange2.BaseContainer);
            }
            else
            {
                itemToChange = lastUsedNodesToUpdate[index];
                itemToChange2 = new KdGPSNode(itemToChange.BaseContainer.GPSPosition2, itemToChange.Id + 1, itemToChange.BaseContainer);
            }

            GPSPosition gpsposition1 = ParseToGpsPostion(gps1);
            GPSPosition gpsposition2 = ParseToGpsPostion(gps2);

            KdGPSNode kdToChange1;
            KdGPSNode kdToChange2;

            if (isParcel)
            {
                Parcel parcel = new Parcel(number, desc, gpsposition1, gpsposition2, !isParcel);

                kdToChange1 = new KdGPSNode(parcel.GPSPosition1, itemToChange.Id, parcel);
                kdToChange2 = new KdGPSNode(parcel.GPSPosition2, itemToChange2.Id, parcel);
                if (itemToChange.EqualTo(kdToChange1) && itemToChange2.EqualTo(kdToChange2))
                {
                    itemToChange.BaseContainer.Number = number;
                    itemToChange.BaseContainer.Desc = desc;
                    return;
                }
                else
                {
                    treeOfMixPP.Delete(itemToChange);
                    treeOfMixPP.Delete(itemToChange2);
                    treeOfParcels.Delete(itemToChange2);
                    treeOfParcels.Delete(itemToChange);
                    treeOfMixPP.Insert(kdToChange1);
                    treeOfMixPP.Insert(kdToChange2);
                    treeOfParcels.Insert(kdToChange1);
                    treeOfParcels.Insert(kdToChange2);

                    List<KdGPSNode> list = FindByGPS(gps1, !isParcel);
                    list.AddRange(FindByGPS(gps2, !isParcel));
                    foreach (KdGPSNode node in list)
                    {
                        if (node.EqualTo(kdToChange1) && node.EqualTo(kdToChange2))
                        {
                            if (!node.BaseContainer.isProcessed)
                            {
                                parcel.Properties.Add(node.BaseContainer as Property);
                                parcel.Properties[parcel.Properties.Count - 1].Parcels.Add(parcel);

                                node.BaseContainer.isProcessed = true;
                                continue;
                            }
                            else
                            {
                                node.BaseContainer.isProcessed = false;
                                continue;

                            }
                        }
                        parcel.Properties.Add(node.BaseContainer as Property);
                        parcel.Properties[parcel.Properties.Count - 1].Parcels.Add(parcel);
                    }
                }

            }
            else
            {
                Property property = new Property(number, desc, gpsposition1, gpsposition2, !isParcel);

                kdToChange1 = new KdGPSNode(property.GPSPosition1, itemToChange.Id, property);
                kdToChange2 = new KdGPSNode(property.GPSPosition2, itemToChange2.Id, property);
                if (itemToChange.EqualTo(kdToChange1) && itemToChange2.EqualTo(kdToChange2))
                {
                    itemToChange.BaseContainer.Number = number;
                    itemToChange.BaseContainer.Desc = desc;
                    return;
                }
                else
                {
                    treeOfMixPP.Delete(itemToChange);
                    treeOfMixPP.Delete(itemToChange2);
                    treeOfProperties.Delete(itemToChange2);
                    treeOfProperties.Delete(itemToChange);
                    treeOfMixPP.Insert(kdToChange1);
                    treeOfMixPP.Insert(kdToChange2);
                    treeOfProperties.Insert(kdToChange1);
                    treeOfProperties.Insert(kdToChange2);

                    List<KdGPSNode> list = FindByGPS(gps1, !isParcel);
                    list.AddRange(FindByGPS(gps2, !isParcel));
                    foreach (KdGPSNode node in list)
                    {
                        if (node.EqualTo(kdToChange1) && node.EqualTo(kdToChange2))
                        {
                            if (!node.BaseContainer.isProcessed)
                            {
                                property.Parcels.Add(node.BaseContainer as Parcel);
                                property.Parcels[property.Parcels.Count -1].Properties.Add(property);
                                node.BaseContainer.isProcessed = true;
                                continue;
                            }
                            else
                            {
                                node.BaseContainer.isProcessed = false;
                                continue;

                            }
                        }
                        property.Parcels.Add(node.BaseContainer as Parcel);
                        property.Parcels[property.Parcels.Count - 1].Properties.Add(property);

                    }
                }
            }
        }
        public void Save(string filePath)
        {
            WriteToCsv(filePath, GetAllItems());
        }
        private void WriteToCsv(string filePath, List<KdGPSNode> data)
        {
            using StreamWriter writer = new StreamWriter(filePath);

            foreach (var item in data)
            {

                writer.WriteLine($"{(item.BaseContainer.IsProperty ? 1 : 0)};{item.BaseContainer.GPSPosition1.GetStringDiff()};{item.BaseContainer.GPSPosition2.GetStringDiff()};{item.BaseContainer.Number};{item.BaseContainer.Desc}");
            }
            writer.Close();
        }

        public void Load(string filePath)
        {
            treeOfMixPP.Root = null; ;
            treeOfParcels.Root = null;
            treeOfProperties.Root = null;
            using StreamReader reader = new StreamReader(filePath);
            int counter = 1;
            string? line = reader.ReadLine();
            while (line != null)
            {
                var fields = line.Split(';');
                bool isProperty = fields[0] == "1";
                string gpsstring1 = fields[1] + ";" + fields[2];
                string gpsstring2 = fields[3] + ";" + fields[4];
                var number = int.Parse(fields[5], CultureInfo.InvariantCulture);
                var desc = fields[6];
                GPSPosition gps1 = new GPSPosition(ParseToGpsPostion2(gpsstring1));
                GPSPosition gps2 = new GPSPosition(ParseToGpsPostion2(gpsstring2));
                Parcel p;
                Property prop;
                KdGPSNode kd1, kd2;
                if (isProperty)
                {
                    prop = new Property(number, desc, gps1, gps2, isProperty);
                    kd1 = new KdGPSNode(gps1, counter, prop);
                    counter++;
                    kd2 = new KdGPSNode(gps2, counter, prop);
                    counter++;
                    treeOfMixPP.Insert(kd1);
                    treeOfMixPP.Insert(kd2);
                    treeOfProperties.Insert(kd1);
                    treeOfProperties.Insert(kd2);
                    List<KdGPSNode> list = FindByGPS(gps1.GetString(), true);
                    list.AddRange(FindByGPS(gps2.GetString(), true));
                    foreach (KdGPSNode node in list)
                    {
                        if (node.EqualTo(kd1) && node.EqualTo(kd2))
                        {
                            if (!node.BaseContainer.isProcessed)
                            {
                                prop.Parcels.Add(node.BaseContainer as Parcel);
                                prop.Parcels[prop.Parcels.Count - 1].Properties.Add(prop);

                                node.BaseContainer.isProcessed = true;
                                continue;
                            }
                            else
                            {
                                node.BaseContainer.isProcessed = false;
                                continue;

                            }
                        }
                        prop.Parcels.Add(node.BaseContainer as Parcel);
                        prop.Parcels[prop.Parcels.Count - 1].Properties.Add(prop);

                    }
                }
                else
                {
                    p = new Parcel(number, desc, gps1, gps2, isProperty);
                    kd1 = new KdGPSNode(gps1, counter, p);
                    counter++;
                    kd2 = new KdGPSNode(gps2, counter, p);
                    counter++;
                    treeOfMixPP.Insert(kd1);
                    treeOfMixPP.Insert(kd2);
                    treeOfParcels.Insert(kd1);
                    treeOfParcels.Insert(kd2);
                    List<KdGPSNode> list = FindByGPS(gps1.GetString(), false);
                    list.AddRange(FindByGPS(gps2.GetString(), false));
                    foreach (KdGPSNode node in list)
                    {
                        if (node.EqualTo(kd1) && node.EqualTo(kd2))
                        {
                            if (!node.BaseContainer.isProcessed)
                            {
                                p.Properties.Add(node.BaseContainer as Property);
                                p.Properties[p.Properties.Count-1].Parcels.Add(p);
                                node.BaseContainer.isProcessed = true;
                                continue;
                            }
                            else
                            {
                                node.BaseContainer.isProcessed = false;
                                continue;

                            }
                        }
                        p.Properties.Add(node.BaseContainer as Property);
                        p.Properties[p.Properties.Count - 1].Parcels.Add(p);

                    }
                }
                line = reader.ReadLine();
            }
            generatorManager.IdCounter = counter - 1;
        }
    }
}
