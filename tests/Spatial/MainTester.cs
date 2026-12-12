using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;


namespace Tester
{
    public abstract class MainTester
    {
        public Random randomizer = new Random(7); // DateTime.Now.Millisecond
        private HashSet<string> uniqueStrings = new HashSet<string>();


        protected abstract void CreateTree(double maxCoordinate);
        protected abstract TestModel CreateModel(double b, double c);
        protected abstract void Insert(TestModel model);
        protected abstract List<TestModel> Find(TestModel model);
        protected abstract IReadOnlyList<TestModel> IntervalFind(TestModel lowerBound, TestModel upperBound);
        public void RunCsv(string? nodesPath = null, string? queriesPath = null,
            bool verifyResults = true, int? maxNodes = null, int? maxQueries = null)
        {
            nodesPath ??= Path.Combine(AppContext.BaseDirectory, "data", "nodes.csv");
            queriesPath ??= Path.Combine(AppContext.BaseDirectory, "data", "queries.csv");

            Console.WriteLine($"Starting CSV test: {GetType().Name}");
            CsvTestData csv = CsvTestData.Load(nodesPath, queriesPath, maxNodes, maxQueries);
            Console.WriteLine($"Loaded {csv.Nodes.Count} nodes and {csv.Queries.Count} interval queries.");
            Console.WriteLine($"Result verification: {verifyResults}");
            CreateTree(csv.MaxCoordinate);
            List<TestModel> data = new List<TestModel>(csv.Nodes.Count);

            double totalTime = 0;

            foreach (CsvTestData.Node node in csv.Nodes)
            {
                TestModel model = CreateModel(node.B, node.C);
                Stopwatch sw = Stopwatch.StartNew();
                Insert(model);
                data.Add(model);
                sw.Stop();
                totalTime += sw.Elapsed.TotalMilliseconds;

            }
            Console.WriteLine($"Inserted {csv.Nodes.Count} nodes in {totalTime:F2} ms, average time per insert: {totalTime / csv.Nodes.Count:F4} ms");
            totalTime = 0;
            List<int> notFound = new List<int>();
            for (int i = 0; i < csv.Queries.Count; i++)
            {
                CsvTestData.Query query = csv.Queries[i];
                TestModel lower = CreateModel(query.MinB, query.MinC);
                TestModel upper = CreateModel(query.MaxB, query.MaxC);
                Stopwatch sw = Stopwatch.StartNew();

                IReadOnlyList<TestModel> found = IntervalFind(lower, upper);
                sw.Stop();
                totalTime += sw.Elapsed.TotalMilliseconds;

                if (verifyResults)
                {
                    Dictionary<(double, double), int> expected = data.Where(model => model.InInterval(lower, upper))
                        .GroupBy(model => (model.B, model.C)).ToDictionary(group => group.Key, group => group.Count());
                    Dictionary<(double, double), int> actual = found.GroupBy(model => (model.B, model.C))
                        .ToDictionary(group => group.Key, group => group.Count());
                    if (expected.Count != actual.Count || expected.Any(pair => !actual.TryGetValue(pair.Key, out int count) || count != pair.Value))
                        throw new InvalidOperationException($"{GetType().Name}: interval query {query.Id} does not match the linear reference.");
                }
                /*Console.WriteLine($"Starting CSV test: {found.Count} results found for query {query.MinB}, {query.MinC} to {query.MaxB}, {query.MaxC}");
                foreach (TestModel model in found)
                {
                    Console.WriteLine($"Found: {model.B}, {model.C}");
                } */
            }
            Console.WriteLine($"PASS: {csv.Queries.Count} interval queries in {totalTime:F2} ms (verification: {verifyResults}).");

        }

        public void Run(int amountOperations = 10000)
        {
            Console.WriteLine("Starting");
            double maxForDouble = 10;
            CreateTree(maxForDouble);
            double percentageOfInsert = 0.6;
            List<TestModel> data = new List<TestModel>();
            List<int> notFound = new List<int>();


            for (int i = 0; i < amountOperations; i++)
            {
                TestModel model = CreateModel(DoubleGenerator(1, maxForDouble), DoubleGenerator(1, maxForDouble));
                data.Add(model);
                Insert(model);
            }
            for (int i = 0; i < amountOperations; i++)
            {
                double num = randomizer.NextDouble();
                Console.WriteLine(i);
                if(num < percentageOfInsert)
                {
                    TestModel model = CreateModel(DoubleGenerator(1, maxForDouble), DoubleGenerator(1, maxForDouble));
                    data.Add(model);
                    Insert(model);
                }
                else
                {
                    if (data.Count > 0)
                    {
                        TestModel a = data[randomizer.Next(data.Count)];
                        TestModel b = data[randomizer.Next(data.Count)];

                        TestModel lowerBound = CreateModel(Math.Min(a.B, b.B),Math.Min(a.C, b.C));
                        TestModel upperBound = CreateModel(Math.Max(a.B, b.B),Math.Max(a.C, b.C));
                        IReadOnlyList<TestModel> t = IntervalFind(lowerBound, upperBound);
                        List<TestModel> list = data.Where(o => o.InInterval(lowerBound, upperBound)).ToList();
                        if(t.Count != list.Count)
                        {
                            Console.WriteLine("Count mismatch");
                        }

                        foreach (TestModel model in list)
                        {
                            if (!t.Contains(model))
                            {
                                notFound.Add(i);
                                continue;
                            }
                        }
                    }
                }
            }
            if (notFound.Count > 0)
            {
                Console.WriteLine($"Not found: {string.Join(", ", notFound)}");
            }
            Console.WriteLine("Ending");
        }
        private int IntegerGenerator(int length)
        {
            return randomizer.Next(1, length);
        }

        private double DoubleGenerator(double min, double max)
        {
            return min + randomizer.NextDouble() * (max - min);
        }
    }
}
