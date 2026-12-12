using QuadTreePoint;

namespace Tester
{
    public class Quad3Tester : MainTester
    {
        private QuadTreeFloatPoint<Quad3TestModel> tree = null!;
        private readonly Dictionary<(double, double), Quad3TestModel> points = new();

        protected override void CreateTree(double maxCoordinate)
        {
            points.Clear();
            tree = new QuadTreeFloatPoint<Quad3TestModel>(maxCoordinate / 2f, maxCoordinate / 2f, maxCoordinate / 2f, 30);
        }

        protected override TestModel CreateModel(double b, double c) => new Quad3TestModel(b, c);

        protected override void Insert(TestModel model)
        {
            (double B, double C) key = (model.B, model.C);
            if (!points.TryGetValue(key, out Quad3TestModel? point))
            {
                point = (Quad3TestModel)model;
                tree.Insert(point);
                points.Add(key, point);
            }
            point.Records.Add(model);
        }

        protected override List<TestModel> Find(TestModel model) => IntervalFind(model, model);

        protected override List<TestModel> IntervalFind(TestModel lowerBound, TestModel upperBound)
        {
            // Query uses open bounds. Expand by adjacent doubles, then apply the
            // inclusive comparison to preserve exact query bounds.
            double left = Math.BitDecrement(lowerBound.B);
            double top = Math.BitDecrement(lowerBound.C);
            double width = Math.BitIncrement(Math.BitIncrement(upperBound.B) - left);
            double height = Math.BitIncrement(Math.BitIncrement(upperBound.C) - top);
            return tree.Query(left, top, width, height)
                .SelectMany(point => point.Records)
                .Where(record => record.InInterval(lowerBound, upperBound)).ToList();
        }
    }
}
