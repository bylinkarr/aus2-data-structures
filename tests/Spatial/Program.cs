using Tester;

internal class Program
{
    private static void Main(string[] args)
    {
        string selection = args.Length > 0 ? args[0].ToLowerInvariant() : "all";
        string? nodes = args.Length > 1 ? args[1] : null;
        string? queries = args.Length > 2 ? args[2] : null;
        Dictionary<string, Func<MainTester>> testers = new Dictionary<string, Func<MainTester>>
        {
            ["kd"] = () => new KdTester(),
            ["quad"] = () => new QuadTester(),
            ["hybrid"] = () => new QuadWithKdTester(),
            ["kd1"] = () => new Kd1Tester(),
            ["kd2"] = () => new Kd2Tester(),
            ["kd3"] = () => new Kd3Tester(),
            ["quad1"] = () => new Quad1Tester(),
            ["quad2"] = () => new Quad2Tester(),
            ["quad3"] = () => new Quad3Tester()
        };
        if (selection == "all")
        {
            foreach (string key in new[] { "kd", "quad", "hybrid" }) testers[key]().RunCsv(nodes, queries);
        }
        else if (testers.TryGetValue(selection, out Func<MainTester>? create)) create().RunCsv(nodes, queries);
        else throw new ArgumentException("Použitie: [all|kd|quad|hybrid|kd1|kd2|kd3|quad1|quad2|quad3] [nodes.csv queries.csv]");
    }
}
