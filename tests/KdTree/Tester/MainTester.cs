using KdTree;

namespace NeupauerPeterAus2.Tester
{
    //Provides testing for data structures
    public class MainTester
    {
        public Random randomizer = new Random(7);
        private HashSet<string> uniqueStrings = new HashSet<string>();


        public static void StartKDTest()
        {
            MainTester m = new MainTester();
            m.ss();
        }

        public void ss()
        {
            Console.WriteLine("Starting");
            KdTree<TestingModel> tree = new KdTree<TestingModel>(2);
            int amountOperations = 20000;
            int minForDouble = 1;
            int maxForDouble = 50;
            List<TestingModel> data = new List<TestingModel>();


            for (int i = 0; i < amountOperations; i++)
            {
                string uniqueString = StringGenerator(10);

                TestingModel model = new TestingModel(uniqueString, IntegerGenerator(maxForDouble), IntegerGenerator(maxForDouble));

                data.Add(model);
                tree.Insert(model);
            }
            for (int i = 0; i < amountOperations; i++)
            {
                int num = IntegerGenerator(3);

                if (num == 0)
                {
                    if (data.Count > 0)
                    {
                        int nume = randomizer.Next(0, data.Count);
                        TestingModel model = data[nume];

                        if (!tree.Delete(model))
                        {
                            Console.WriteLine("Not found " + model.B + " and " + model.C);
                        }
                        else
                        {
                            data.RemoveAt(nume);
                        }
                    }
                }
                else if (num == 1)
                {
                    if (data.Count > 0)
                    {
                        TestingModel randomModel = data[randomizer.Next(0, data.Count)];
                        List<TestingModel> t = tree.Find(randomModel);
                        if (t.Count > 0)
                        {
                            List<TestingModel> list = data.Where(o => o.EqualTo(randomModel)).ToList();
                            foreach (TestingModel model in list)
                            {
                                if (!t.Contains(model))
                                {
                                    Console.WriteLine("found null");
                                }
                            }
                        }
                        else
                            Console.WriteLine("not found ");
                    }
                }
                else
                {
                    string uniqueString = StringGenerator(10);

                    TestingModel model = new TestingModel(uniqueString, IntegerGenerator(maxForDouble), IntegerGenerator(maxForDouble));

                    data.Add(model);
                    tree.Insert(model);
                }
                if (tree.GetCount() != data.Count)
                {
                    Console.WriteLine("Counts are not the same");
                }
            }
            Console.WriteLine("Ending");
        }

        private string StringGenerator(int length)
        {
            string listOfLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

            string s = "aaaaaaaaaa";
            do
            {
                char[] newString = new char[length];
                for (int i = 0; i < length; i++)
                {
                    newString[i] = listOfLetters[randomizer.Next(listOfLetters.Length)];
                    s = new string(newString);
                }
            } while (!uniqueStrings.Add(s));

            return s;
        }

        private int IntegerGenerator(int length)
        {
            return randomizer.Next(1, length);
        }

        private double DoubleGenerator(int min, int max)
        {
            return min + randomizer.NextDouble() * (max - min);
        }
    }
}

