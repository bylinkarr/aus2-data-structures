using System.Globalization;

namespace Tester
{
    internal sealed class CsvTestData
    {
        internal readonly record struct Node(double B, double C);
        internal readonly record struct Query(string Id, double MinB, double MinC, double MaxB, double MaxC);

        public List<Node> Nodes { get; }
        public List<Query> Queries { get; }
        public double MaxCoordinate { get; }

        private CsvTestData(List<Node> nodes, List<Query> queries, double maxCoordinate)
        {
            Nodes = nodes;
            Queries = queries;
            MaxCoordinate = maxCoordinate;
        }

        public static CsvTestData Load(string nodesPath, string queriesPath, int? maxNodes, int? maxQueries)
        {
            if (maxNodes.HasValue && maxNodes.Value <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxNodes));
            if (maxQueries.HasValue && maxQueries.Value <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxQueries));

            List<Node> nodes = new List<Node>();
            List<Query> queries = new List<Query>();
            double maxCoordinate = 0;

            foreach ((string[] Fields, int Line) row in ReadRows(nodesPath, "id;lat;lon", maxNodes))
            {
                double lat = ParseCoordinate(row.Fields[1], nodesPath, row.Line);
                double lon = ParseCoordinate(row.Fields[2], nodesPath, row.Line);
                nodes.Add(new Node(lat, lon));
                maxCoordinate = Math.Max(maxCoordinate, Math.Max(lat, lon));
            }

            foreach ((string[] Fields, int Line) row in ReadRows(queriesPath, "id;min_lat;min_lon;max_lat;max_lon", maxQueries))
            {
                double minLat = ParseCoordinate(row.Fields[1], queriesPath, row.Line);
                double minLon = ParseCoordinate(row.Fields[2], queriesPath, row.Line);
                double maxLat = ParseCoordinate(row.Fields[3], queriesPath, row.Line);
                double maxLon = ParseCoordinate(row.Fields[4], queriesPath, row.Line);
                if (minLat > maxLat || minLon > maxLon)
                    throw new InvalidDataException($"{queriesPath}, line {row.Line}: reversed interval bounds.");

                queries.Add(new Query(row.Fields[0], minLat, minLon, maxLat, maxLon));
                maxCoordinate = Math.Max(maxCoordinate, Math.Max(maxLat, maxLon));
            }

            if (nodes.Count == 0 || queries.Count == 0)
                throw new InvalidDataException("Both CSV files must contain data rows.");

            return new CsvTestData(nodes, queries, maxCoordinate + 1);
        }

        private static double ParseCoordinate(string value, string path, int line)
        {
            if (!double.TryParse(value, NumberStyles.Float,
                    CultureInfo.InvariantCulture, out double coordinate) || !double.IsFinite(coordinate))
                throw new InvalidDataException($"{path}, line {line}: invalid coordinate '{value}'.");
            return coordinate;
        }

        private static IEnumerable<(string[] Fields, int Line)> ReadRows(string path, string header, int? limit)
        {
            using StreamReader reader = new StreamReader(path);
            if (!string.Equals(reader.ReadLine()?.Trim(), header, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"{path}: expected CSV header '{header}'.");

            int columns = header.Split(';').Length;
            int lineNumber = 1;
            int rowsRead = 0;
            while (!limit.HasValue || rowsRead < limit.Value)
            {
                string? line = reader.ReadLine();
                if (line == null)
                    yield break;
                lineNumber++;
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] fields = line.Split(';', StringSplitOptions.TrimEntries);
                if (fields.Length != columns || string.IsNullOrEmpty(fields[0]))
                    throw new InvalidDataException($"{path}, line {lineNumber}: invalid CSV row.");
                rowsRead++;
                yield return (fields, lineNumber);
            }
        }
    }
}
