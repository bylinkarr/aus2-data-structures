using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Printing.IndexedProperties;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Xml.Linq;
using NeupauerPeterAUS.Models;

namespace NeupauerPeterAUS.Managers
{
    public class GeneratorManager
    {
        public int IdCounter { get; set; } = 1;
        public Random randomizer = new Random(DateTime.Now.Millisecond);
        FileStream f;
        private List<string> uniqueStrings = new List<string>();

        public GeneratorManager(string fileName)
        {
            f = new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.ReadWrite);
        }
        public List<Customer> GetListOfCustomers(int number)
        {
            List<Customer> customers = new List<Customer>();
            for (int i = 0; i < number; i++)
            {
                string uniqueString = UniqueStringGenerator(10);
                int counter = IntegerGenerator(6);
                Customer model = new Customer(StringGenerator(IntegerGenerator(16)), StringGenerator(IntegerGenerator(21)), IdCounter, uniqueString, GetServiceVisit());
                model.ValidCount++;
                for(int j=1; j < counter; j++)
                {
                    model.ServiceVisit[j] = GetServiceVisit();
                    model.ValidCount++;
                }
                IdCounter++;
                customers.Add(model);
            }
            return customers; 
        }

        public void Save()
        {
            f.Seek(0, SeekOrigin.Begin);
            f.Write(BitConverter.GetBytes(IdCounter),0,4);
            f.Flush();

        }

        public void Load()
        {
            if (f.Length == 0) return;
            f.Seek(0, SeekOrigin.Begin);
            byte[] list = new byte[4];
            f.ReadExactly(list, 0, 4);
            IdCounter = BitConverter.ToInt32(list, 0);
        }
        public void Close()
        {
            f.Close();
        }

        private ServiceVisit GetServiceVisit()
        {
            long unixTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

                int length = IntegerGenerator(11);
                string desc = StringGenerator(20);
                ServiceVisit s = new ServiceVisit(unixTimestamp - IntegerGenerator(100000), DoubleGenerator(1, 100), desc);
                s.ValidCount++;
                for (int i = 1; i < length; i++)
                {
                    s.Desc[s.ValidCount] = StringGenerator(20);
                    s.ValidCount++;
                }
            
            return s; 
        }

        public ServiceVisit GetBasicServiceVisit()
        {
            return new ServiceVisit(0, 0, "a");
        }
        private string StringGenerator(int length)
        {
            string listOfLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz123456789";
            int l = IntegerGenerator(length);
            char[] newString = new char[length];
            for (int i = 0; i < l; i++)
            {
                newString[i] = listOfLetters[randomizer.Next(listOfLetters.Length)];
            }
            return new string(newString);
        }
        private int IntegerGenerator(int length)
        {
            return randomizer.Next(1, length);
        }

        private double DoubleGenerator(int min, int max)
        {
            return min + randomizer.NextDouble() * (max - min);
        }
        private string UniqueStringGenerator(int length)
        {
            string listOfLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz123456789";

            string s = "aaaaaaaaaa";

            while (true)
            {
                char[] newString = new char[length];
                for (int i = 0; i < length; i++)
                {
                    newString[i] = listOfLetters[randomizer.Next(listOfLetters.Length)];
                }
                s = new string(newString);
                if (!uniqueStrings.Contains(s))
                {
                    uniqueStrings.Add(s);
                    break;
                }
            }
            return s;
        }
    }
}
