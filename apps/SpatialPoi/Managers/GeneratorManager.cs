using Sem1_Neupauer.Models;
using System;
using System.Collections.Generic;

namespace Sem1_Neupauer.Managers
{
    public class GeneratorManager
    {
        public int IdCounter { get; set; }

        private readonly Random randomizer = new Random(DateTime.Now.Millisecond);
        public List<POI> GetGeneratedPOIs(int number)
        {
            if (number < 0)
            {
                throw new ArgumentException("Počet bodov nesmie byť záporný.");
            }

            List<POI> list = new List<POI>();
            DateTimeOffset now = DateTimeOffset.UtcNow;
            long oldestTimestamp = now.AddYears(-5).ToUnixTimeMilliseconds();
            long newestTimestamp = now.ToUnixTimeMilliseconds();
            for (int i = 0; i < number; i++)
            {
                GPSPosition position = new GPSPosition(DoubleGenerator(-90, 90), DoubleGenerator(-180, 180));
                long createdAt = TimestampGenerator(oldestTimestamp, newestTimestamp);
                long updatedAt = 0;
                IdCounter++;
                POI poi = new POI(IdCounter, StringGenerator(10), StringGenerator(30), StringGenerator(20), position, createdAt, updatedAt);
                list.Add(poi);
            }

            return list;
        }

        private string StringGenerator(int length)
        {
            string listOfLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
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

        private long TimestampGenerator(long min, long max)
        {
            return randomizer.NextInt64(min, max + 1);
        }
    }
}
