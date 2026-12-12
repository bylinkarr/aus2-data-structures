using Sem2_Neupauer.Models;
using System.IO;

namespace Sem2_Neupauer.Managers
{
    public class GeneratorManager
    {
        public int IdCounter { get; set; }
        public int POICount { get; set; }

        private Random randomizer = new Random();
        private FileStream f;

        public GeneratorManager(string fileName)
        {
            f = new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.ReadWrite);
        }

        public bool Load()
        {
            if (f.Length == 0)
            {
                return false;
            }

            f.Seek(0, SeekOrigin.Begin);
            byte[] list = new byte[sizeof(int) * 2];
            int position = 0;
            while (position < list.Length)
            {
                int count = f.Read(list, position, list.Length - position);
                if (count == 0)
                {
                    throw new EndOfStreamException("V súbore generátora chýbajú údaje.");
                }

                position += count;
            }

            IdCounter = BitConverter.ToInt32(list, 0);
            POICount = BitConverter.ToInt32(list, sizeof(int));
            return true;
        }

        public void Save()
        {
            List<byte> list = new List<byte>();
            list.AddRange(BitConverter.GetBytes(IdCounter));
            list.AddRange(BitConverter.GetBytes(POICount));
            f.Seek(0, SeekOrigin.Begin);
            f.Write(list.ToArray(), 0, list.Count);
            f.SetLength(list.Count);
            f.Flush();
        }

        public List<string> GetString()
        {
            return new List<string>()
            {
                "generator.bin: Offset 0: IdCounter = " + IdCounter,
                "Offset 4: POICount = " + POICount
            };
        }

        public void Close()
        {
            f.Close();
        }

        public POI GetGeneratedPOI()
        {
            GPSPosition position = new GPSPosition(DoubleGenerator(-90, 90), DoubleGenerator(-180, 180));
            long timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            POI poi = new POI(0, StringGenerator(10), StringGenerator(12), position, timestamp, timestamp);
            return poi;
        }

        private string StringGenerator(int length)
        {
            string listOfLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            char[] newString = new char[length];
            for (int i = 0; i < length; i++)
            {
                newString[i] = listOfLetters[IntegerGenerator(listOfLetters.Length)];
            }

            return new string (newString);
        }

        private int IntegerGenerator(int length)
        {
            return randomizer.Next(0, length);
        }

        private double DoubleGenerator(double min, double max)
        {
            return min + randomizer.NextDouble() * (max - min);
        }
    }
}
