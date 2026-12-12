using HeapFile;
using DynamicHash;
using System.Globalization;
using System.Text;
using System.IO;
using Microsoft.VisualBasic.FileIO;
using Sem2_Neupauer.Models;

namespace Sem2_Neupauer.Managers
{
    public class MainManager
    {
        private HeapFile<POI> heapPOIs;
        private DynamicHash<POIID> hashPOIIDs;
        private DynamicHash<POIGPS> hashPOIGPSs;
        private GeneratorManager generatorManager;
        public string DataPath { get; private set; }
        public int Count { get; private set; }

        private const int HeapBlockSize = 182;
        private const int HashIDBlockSize = 22;
        private const int HashGPSBlockSize = 78;
        private const string CsvHeader = "id;name;description;lat;lon;created_at;updated_at";
        public MainManager(string dataPath)
        {
            DataPath = Path.GetFullPath(dataPath);
            Directory.CreateDirectory(DataPath);
            try
            {
                heapPOIs = new HeapFile<POI>(Path.Combine(DataPath, "heapPOI.bin"), Path.Combine(DataPath, "heapPOICor.bin"), HeapBlockSize, new POI());
                hashPOIIDs = new DynamicHash<POIID>(Path.Combine(DataPath, "hashPOIID.bin"), Path.Combine(DataPath, "hashPOIIDCor.bin"), HashIDBlockSize, new POIID());
                hashPOIGPSs = new DynamicHash<POIGPS>(Path.Combine(DataPath, "hashPOIGPS.bin"), Path.Combine(DataPath, "hashPOIGPSCor.bin"), HashGPSBlockSize, new POIGPS());
                generatorManager = new GeneratorManager(Path.Combine(DataPath, "generator.bin"));
                if (generatorManager.Load())
                {
                    Count = generatorManager.POICount;
                }
                else
                {
                    for (int adress = 0; adress < heapPOIs.GetLastFromFile(); adress += HeapBlockSize)
                    {
                        HeapFile.Block<POI> block = heapPOIs.GetBlock(adress);
                        if (block == null)
                        {
                            continue;
                        }

                        for (int i = 0; i < block.ValidCount; i++)
                        {
                            POI poi = block.Records[i];
                            Count++;
                            if (poi.Id > generatorManager.IdCounter)
                            {
                                generatorManager.IdCounter = poi.Id;
                            }
                        }
                    }
                }

            }
            catch
            {
                if (heapPOIs != null)
                {
                    heapPOIs.Close();
                }

                if (hashPOIIDs != null)
                {
                    hashPOIIDs.Close();
                }

                if (hashPOIGPSs != null)
                {
                    hashPOIGPSs.Close();
                }

                if (generatorManager != null)
                {
                    generatorManager.Close();
                }

                throw;
            }
        }

        private void ControlInputGPS(GPSPosition position)
        {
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

        private void ControlInput(POI poi)
        {
            ControlInputGPS(poi.Position);
            if (string.IsNullOrWhiteSpace(poi.Name) || poi.Name.Length > 10)
            {
                throw new ArgumentException("Názov je povinný a môže mať najviac 10 znakov.");
            }

            if (poi.Description == null || poi.Description.Length > 12)
            {
                throw new ArgumentException("Opis môže mať najviac 12 znakov.");
            }

            if (poi.Id <= 0)
            {
                throw new ArgumentException("ID musí byť kladné.");
            }

            DateTimeOffset.FromUnixTimeMilliseconds(poi.CreatedAt);
            DateTimeOffset.FromUnixTimeMilliseconds(poi.UpdatedAt);
            if (poi.UpdatedAt != 0 && poi.UpdatedAt < poi.CreatedAt)
            {
                throw new ArgumentException("Dátum úpravy nemôže byť pred vytvorením.");
            }
        }

        public POI Insert(string name, string description, GPSPosition position)
        {
            if (generatorManager.IdCounter == int.MaxValue)
            {
                throw new InvalidOperationException("Nie je dostupné ďalšie ID.");
            }

            long timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            if (description == null)
            {
                description = "";
            }

            POI poi = new POI(generatorManager.IdCounter + 1, name.Trim(), description, position, timestamp, timestamp);
            InsertRecord(poi);
            return poi;
        }

        private void InsertRecord(POI poi)
        {
            ControlInput(poi);
            POIID index = new POIID(-1, poi.Id);
            if (hashPOIIDs.Find(ref index))
            {
                throw new ArgumentException("Bod s týmto ID už existuje.");
            }

            POIGPS gps = new POIGPS(poi.Position);
            bool found = hashPOIGPSs.Find(ref gps);
            if (found && gps.ValidCount == 2)
            {
                throw new ArgumentException("Na jednej GPS pozícii môžu byť najviac dva body.");
            }

            int adress = heapPOIs.Insert(poi);
            index = new POIID(adress, poi.Id);
            bool idInserted = false;
            try
            {
                if (hashPOIIDs.Insert(index) == -1)
                {
                    throw new InvalidOperationException("Nepodarilo sa vložiť ID index.");
                }

                idInserted = true;
                gps.Add(poi.Id, adress);
                bool inserted;
                if (found)
                {
                    inserted = hashPOIGPSs.Update(gps);
                }
                else
                {
                    inserted = hashPOIGPSs.Insert(gps) != -1;
                }

                if (!inserted)
                {
                    throw new InvalidOperationException("Nepodarilo sa vložiť GPS index.");
                }
            }
            catch
            {
                if (idInserted)
                {
                    hashPOIIDs.Delete(index);
                }

                heapPOIs.Remove(adress, poi);
                throw;
            }

            generatorManager.IdCounter = Math.Max(generatorManager.IdCounter, poi.Id);
            Count++;
        }

        public POI FindByID(int id)
        {
            POIID index = new POIID(-1, id);
            if (!hashPOIIDs.Find(ref index))
            {
                return null;
            }

            POI poi = new POI(id);
            if (!heapPOIs.Find(index.Adress, ref poi))
            {
                throw new InvalidDataException("ID index odkazuje na chýbajúci bod.");
            }

            return poi;
        }

        public List<POI> FindByGPS(GPSPosition position)
        {
            ControlInputGPS(position);
            List<POI> list = new List<POI>();
            POIGPS gps = new POIGPS(position);
            if (!hashPOIGPSs.Find(ref gps))
            {
                return list;
            }

            if (gps.ValidCount > 0)
            {
                POI poi = new POI(gps.Id1);
                if (gps.ValidCount == 2 && gps.Adress1 == gps.Adress2)
                {
                    HeapFile.Block<POI> block = heapPOIs.GetBlock(gps.Adress1);
                    if (block == null)
                    {
                        throw new InvalidDataException("GPS index odkazuje na chýbajúci blok.");
                    }

                    POI first = null;
                    POI second = null;
                    for (int i = 0; i < block.ValidCount; i++)
                    {
                        if (block.Records[i].Id == gps.Id1)
                        {
                            first = block.Records[i].Instance();
                        }

                        if (block.Records[i].Id == gps.Id2)
                        {
                            second = block.Records[i].Instance();
                        }
                    }

                    if (first == null || second == null)
                    {
                        throw new InvalidDataException("GPS index odkazuje na chýbajúci bod.");
                    }

                    list.Add(first);
                    list.Add(second);
                    return list;
                }

                if (!heapPOIs.Find(gps.Adress1, ref poi))
                {
                    throw new InvalidDataException("GPS index odkazuje na chýbajúci bod.");
                }

                list.Add(poi);
            }

            if (gps.ValidCount == 2)
            {
                POI poi = new POI(gps.Id2);
                if (!heapPOIs.Find(gps.Adress2, ref poi))
                {
                    throw new InvalidDataException("GPS index odkazuje na chýbajúci bod.");
                }

                list.Add(poi);
            }

            return list;
        }

        public POI Update(int id, string name, string description)
        {
            POIID index = new POIID(-1, id);
            if (!hashPOIIDs.Find(ref index))
            {
                throw new ArgumentException("Bod s týmto ID neexistuje.");
            }

            POI poi = new POI(id);
            if (!heapPOIs.Find(index.Adress, ref poi))
            {
                throw new InvalidDataException("Bod chýba v heape.");
            }

            poi.Name = name.Trim();
            if (description == null)
            {
                description = "";
            }

            poi.Description = description;
            poi.UpdatedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            ControlInput(poi);
            if (!heapPOIs.Update(index.Adress, poi))
            {
                throw new InvalidOperationException("Bod sa nepodarilo upraviť.");
            }

            return poi;
        }

        public bool Delete(int id)
        {
            POIID index = new POIID(-1, id);
            if (!hashPOIIDs.Find(ref index))
            {
                return false;
            }

            POI poi = new POI(id);
            if (!heapPOIs.Find(index.Adress, ref poi))
            {
                throw new InvalidDataException("Bod chýba v heape.");
            }

            POIGPS gps = new POIGPS(poi.Position);
            if (!hashPOIGPSs.Find(ref gps))
            {
                throw new InvalidDataException("Bod chýba v GPS indexe.");
            }

            POIGPS original = gps.Instance();
            if (!gps.Remove(id))
            {
                throw new InvalidDataException("Bod chýba v GPS indexe.");
            }

            bool gpsChanged;
            if (gps.ValidCount == 0)
            {
                gpsChanged = hashPOIGPSs.Delete(gps);
            }
            else
            {
                gpsChanged = hashPOIGPSs.Update(gps);
            }

            if (!gpsChanged)
            {
                throw new InvalidOperationException("GPS index sa nepodarilo upraviť.");
            }

            bool idDeleted = false;
            try
            {
                if (!hashPOIIDs.Delete(index))
                {
                    throw new InvalidOperationException("ID index sa nepodarilo vymazať.");
                }

                idDeleted = true;
                if (heapPOIs.Remove(index.Adress, poi) == -1)
                {
                    throw new InvalidOperationException("Bod sa nepodarilo vymazať z heapu.");
                }
            }
            catch
            {
                if (idDeleted)
                {
                    hashPOIIDs.Insert(index);
                }

                if (gps.ValidCount == 0)
                {
                    hashPOIGPSs.Insert(original);
                }
                else
                {
                    hashPOIGPSs.Update(original);
                }

                throw;
            }

            Count--;
            return true;
        }

        public void GenerateAndInsertItems(int number)
        {
            if (number < 0)
            {
                throw new ArgumentException("Počet bodov musí byť nezáporný.");
            }

            for (int i = 0; i < number; i++)
            {
                POI poi = generatorManager.GetGeneratedPOI();
                while (FindByGPS(poi.Position).Count == 2)
                {
                    poi = generatorManager.GetGeneratedPOI();
                }

                Insert(poi.Name, poi.Description, poi.Position);
            }
        }

        private string QuoteCsvField(string value)
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        public void ExportCSV(string filePath)
        {
            if (Path.GetFullPath(filePath).StartsWith(DataPath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("CSV ulož mimo priečinka binárnej databázy.");
            }

            using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.WriteLine(CsvHeader);
                for (int adress = 0; adress < heapPOIs.GetLastFromFile(); adress += HeapBlockSize)
                {
                    HeapFile.Block<POI> block = heapPOIs.GetBlock(adress);
                    if (block == null)
                    {
                        continue;
                    }

                    for (int i = 0; i < block.ValidCount; i++)
                    {
                        POI poi = block.Records[i];
                        writer.WriteLine(poi.Id.ToString(CultureInfo.InvariantCulture) + ";" + QuoteCsvField(poi.Name) + ";" + QuoteCsvField(poi.Description) + ";" + poi.Position.Latitude.ToString("F5", CultureInfo.InvariantCulture) + ";" + poi.Position.Longitude.ToString("F5", CultureInfo.InvariantCulture) + ";" + poi.CreatedAt.ToString(CultureInfo.InvariantCulture) + ";" + poi.UpdatedAt.ToString(CultureInfo.InvariantCulture));
                    }
                }
            }
        }

        private POI ReadPOI(string[] fields)
        {
            if (fields == null || fields.Length != 7)
            {
                throw new FormatException("Každý riadok CSV musí obsahovať 7 údajov.");
            }

            int id = int.Parse(fields[0], CultureInfo.InvariantCulture);
            string name = fields[1];
            string description = fields[2];
            double latitude = double.Parse(fields[3], CultureInfo.InvariantCulture);
            double longitude = double.Parse(fields[4], CultureInfo.InvariantCulture);
            ControlInputGPS(latitude, longitude);
            long createdAt = long.Parse(fields[5], CultureInfo.InvariantCulture);
            long updatedAt = long.Parse(fields[6], CultureInfo.InvariantCulture);
            POI poi = new POI(id, name, description, new GPSPosition(latitude, longitude), createdAt, updatedAt);
            ControlInput(poi);
            return poi;
        }

        public int ImportCSV(string filePath)
        {
            int count = 0;
            using (TextFieldParser reader = new TextFieldParser(filePath, Encoding.UTF8))
            {
                reader.SetDelimiters(";");
                reader.HasFieldsEnclosedInQuotes = true;
                reader.TrimWhiteSpace = false;
                string[] header = reader.ReadFields();
                if (header == null || string.Join(";", header) != CsvHeader)
                {
                    throw new FormatException("Nesprávna hlavička CSV súboru.");
                }

                while (!reader.EndOfData)
                {
                    long line = reader.LineNumber;
                    try
                    {
                        POI poi = ReadPOI(reader.ReadFields());
                        InsertRecord(poi);
                        count++;
                    }
                    catch (Exception error)
                    {
                        throw new FormatException("Chyba CSV na riadku " + line + ": " + error.Message + " Pridaných bodov: " + count + ".", error);
                    }
                }
            }

            return count;
        }

        public List<string> GetAllFileContents()
        {
            List<string> list = new List<string>();
            list.Add("================ HEAP FILE — heapPOI.bin ================");
            list.AddRange(heapPOIs.GetString());
            list.Add("");
            list.Add("================ HASH ID — hashPOIID.bin ================");
            list.AddRange(hashPOIIDs.GetString());
            list.Add("");
            list.Add("================ HASH GPS — hashPOIGPS.bin ================");
            list.AddRange(hashPOIGPSs.GetString());
            list.Add("");
            list.Add("================ GENERÁTOR ID — generator.bin ================");
            generatorManager.POICount = Count;
            list.AddRange(generatorManager.GetString());
            return list;
        }

        public void Save()
        {
            heapPOIs.Save();
            hashPOIIDs.SaveCor();
            hashPOIGPSs.SaveCor();
            generatorManager.POICount = Count;
            generatorManager.Save();

            heapPOIs.Close();
            hashPOIIDs.Close();
            hashPOIGPSs.Close();
            generatorManager.Close();
        }
    }
}
