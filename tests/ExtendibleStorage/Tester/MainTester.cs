using HeapFile;
using NeupauerPeterAUS.Hash;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;


namespace NeupauerPeterAUS.Tester
{
    public class MainTester
    {
         public Random randomizer = new Random(7);
        //public Random randomizer = new Random(7);

        List<string> uniqueStrings = new List<string>();

        public static void StartHeapTest()
        {
            MainTester m = new MainTester();
            m.HeapFileTests();
            m.HashFile();
           // m.HashFile2();

        }
        public void HeapFileTests()
        {
            Console.WriteLine("Starting");
            TestingModel mod = new TestingModel("0", "0", 0, "0");
            HeapFile<TestingModel> hp = new HeapFile<TestingModel>(System.IO.Path.Combine(System.AppContext.BaseDirectory, "test.bin"), System.IO.Path.Combine(System.AppContext.BaseDirectory, "managmentFile.bin"), 448, mod);
            int amountOperations = 100;
            List<TestingModel> data = new List<TestingModel>(); 
            List<int> adresses = new List<int>();
            int id = 1;



            for (int i = 0; i < amountOperations; i++)
            {
                string uniqueString = UniqueStringGenerator(10);

                TestingModel model = new TestingModel(StringGenerator(IntegerGenerator(15) + 1), StringGenerator(IntegerGenerator(20) + 1), id, uniqueString);

                data.Add(model);
                adresses.Add(hp.Insert(model));
                Console.WriteLine("adding " + id + " at " + adresses[adresses.Count-1]);
                id++;
            }
            Console.WriteLine("Out of insert");
            for (int i = 0; i < amountOperations; i++)
            {
                int num = IntegerGenerator(3);

                
                if (num == 0)
                {
                    if (data.Count > 0)
                    {
                        int nume = randomizer.Next(0, data.Count);
                        TestingModel model = data[nume].Instance();
                        int adressToremove = adresses[nume];

                        int returnedAdress = hp.Remove(adressToremove, model);
                        if (returnedAdress == -1)
                        {
                            Console.WriteLine("Record not deleted with id " + model.Id);
                            return;
                        }
                        else
                        {
                            Console.WriteLine("Record  deleted with id " + model.Id + " on adress " + returnedAdress);
                            data.RemoveAt(nume);
                            int adress = adresses[nume];
                            adresses.RemoveAt(nume);
                            if(!adresses.Contains(adress))
                            {
                                if(adress != returnedAdress)
                                {
                                    if(returnedAdress < 0)
                                        Console.WriteLine("Length changed to: " +0);
                                    else
                                        Console.WriteLine("Length changed to: " + returnedAdress);

                                }
                                else
                                {
                                    Console.WriteLine("Free block at " + adress);
                                }
                            }
                        }
                    }
                }
                else if (num == 1)
                {
                    if (data.Count > 0)
                    {
                        int cislo = randomizer.Next(0, data.Count);
                        TestingModel randomModel =data[cislo].Instance();
                        bool t = hp.Find(adresses[cislo],ref randomModel);
                        if (t)
                        {
                            Console.WriteLine("Record Found with id " + randomModel.Id  + " on adress " + adresses[cislo]);
                        } else
                            Console.WriteLine("Not found on adress " + adresses[cislo]);
                    }
                }
                else
                {
                    string uniqueString = UniqueStringGenerator(10);
                    
                    TestingModel model = new TestingModel(StringGenerator(IntegerGenerator(15) + 1),StringGenerator(IntegerGenerator(20) + 1),id, uniqueString);
                    data.Add(model);
                    adresses.Add(hp.Insert(model));
                    Console.WriteLine("adding " + id + " at " + adresses[adresses.Count - 1]);
                    id++;
                }
            }
            Console.WriteLine("Ending");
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
                    s = new string(newString);
                }
                if (!uniqueStrings.Contains(s))
                {
                    uniqueStrings.Add(s);
                    break;
                }
            }
            return s;
        }
        public void HashFile2()
        {
            Console.WriteLine("Starting");
            uniqueStrings.Clear();
            TestingModel mod = new TestingModel("0", "0", 0, "0");
            ExtentibleHash<TestingModel> hp = new ExtentibleHash<TestingModel>(System.IO.Path.Combine(System.AppContext.BaseDirectory, "test2.bin"),System.IO.Path.Combine(System.AppContext.BaseDirectory, "test2coor.bin"), 224, mod);
            string uniqueString = UniqueStringGenerator(10);

            TestingModel model1 = new TestingModel(StringGenerator(IntegerGenerator(15) + 1), StringGenerator(IntegerGenerator(20) + 1), 3507309, uniqueString);
            TestingModel model2 = new TestingModel(StringGenerator(IntegerGenerator(15) + 1), StringGenerator(IntegerGenerator(20) + 1), 2987093, uniqueString);

            TestingModel model3 = new TestingModel(StringGenerator(IntegerGenerator(15) + 1), StringGenerator(IntegerGenerator(20) + 1), 2801205, uniqueString);

            TestingModel model4 = new TestingModel(StringGenerator(IntegerGenerator(15) + 1), StringGenerator(IntegerGenerator(20) + 1), 6453268, uniqueString);
            TestingModel model5 = new TestingModel(StringGenerator(IntegerGenerator(15) + 1), StringGenerator(IntegerGenerator(20) + 1), 5662533, uniqueString);


            List<TestingModel> data = new List<TestingModel>();
            List<int> adresses = new List<int>();
            hp.Insert(model1);
            hp.Insert(model2);

            hp.Insert(model3);

            hp.Insert(model4);
            hp.Insert(model5);

        }

            public void HashFile()
        {
            Console.WriteLine("Starting");
            uniqueStrings.Clear();
            TestingModel mod = new TestingModel("0", "0", 0, "0");
            ExtentibleHash<TestingModel> hp = new ExtentibleHash<TestingModel>(System.IO.Path.Combine(System.AppContext.BaseDirectory, "test2.bin"), System.IO.Path.Combine(System.AppContext.BaseDirectory, "test2Corr.bin"), 224, mod);
            int amountOperations = 100;
            List<TestingModel> data = new List<TestingModel>();
            List<int> adresses = new List<int>();
            int id = 1;



            for (int i = 0; i < amountOperations; i++)
            {
                string uniqueString = UniqueStringGenerator(10);

                TestingModel model = new TestingModel(StringGenerator(IntegerGenerator(15) + 1), StringGenerator(IntegerGenerator(20) + 1), id, uniqueString);

                data.Add(model);
                adresses.Add(hp.Insert(model));
                Console.WriteLine("adding " + id + " at " + adresses[adresses.Count - 1]);
                id++;
            }
            Console.WriteLine("Out of insert");
            for (int i = 0; i < amountOperations; i++)
            {
                int num = IntegerGenerator(3);


                if (num == 0)
                {
                    if (data.Count > 0)
                    {
                        int cislo = randomizer.Next(0, data.Count);
                        TestingModel randomModel = data[cislo].Instance();

                        bool t = hp.Find(ref randomModel);
                        if (t)
                        {
                            Console.WriteLine("Record Found with id " + randomModel.Id + " on adress " + adresses[cislo]);
                        }
                        else
                            Console.WriteLine("Not found on  " + randomModel.Id + " adress " + adresses[cislo]);
                    }
                }
                else if (num == 1)
                {
                    if (data.Count > 0)
                    {
                        int cislo = randomizer.Next(0, data.Count);
                        TestingModel randomModel = data[cislo].Instance();
                        bool t = hp.Remove(randomModel);
                        if (t)
                        {
                            Console.WriteLine("Record Deletedund with id " + randomModel.Id + " on adress " + adresses[cislo]);

                        }
                        else
                            Console.WriteLine("Not Deleted with id " + randomModel.Id + " on adress " + adresses[cislo]);
                    }
                }
                else
                {
                    string uniqueString = UniqueStringGenerator(10);

                    TestingModel model = new TestingModel(StringGenerator(IntegerGenerator(15) + 1), StringGenerator(IntegerGenerator(20) + 1), id, uniqueString);
                    data.Add(model);
                    adresses.Add(hp.Insert(model));
                    Console.WriteLine("adding " + id + " at " + adresses[adresses.Count - 1]);
                    id++;
                }
            }
            Console.WriteLine("Ending");
        }

        private string StringGenerator(int length)
        {
            string listOfLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

            char[] newString = new char[length];
            for (int i = 0; i < length; i++)
            {
                newString[i] = listOfLetters[randomizer.Next(listOfLetters.Length)];
            }
            return new string(newString);
        }
        private int IntegerGenerator(int length)
        {
            return randomizer.Next(0, length);
        }

        private double DoubleGenerator(int min, int max)
        {
            return min + randomizer.NextDouble() * (max - min);
        }
    }
}
