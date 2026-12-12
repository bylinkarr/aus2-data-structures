namespace Tester
{
    public class Quad1Tester : MainTester
    {
        private QuadTree.QuadTree<TestModel> tree = null!;
        private double maxCoordinate;

        protected override void CreateTree(double maxCoordinate)
        {
            this.maxCoordinate = maxCoordinate;
            tree = new QuadTree.QuadTree<TestModel>(
                new QuadTree.QuadRectangle<TestModel>(0, 0, maxCoordinate, maxCoordinate), 30);
        }

        protected override TestModel CreateModel(double b, double c) => new Quad1TestModel(b, c);

        protected override void Insert(TestModel model)
        {
            if (!tree.Insert(((Quad1TestModel)model).Element))
                throw new InvalidOperationException("QuadTree1 rejected the test record.");
        }

        protected override List<TestModel> Find(TestModel model) => IntervalFind(model, model);

        protected override List<TestModel> IntervalFind(TestModel lowerBound, TestModel upperBound) =>
            Query(new QuadTree.QuadRectangle<TestModel>(lowerBound.B, lowerBound.C,
                upperBound.B - lowerBound.B, upperBound.C - lowerBound.C));

        private List<TestModel> Query(QuadTree.QuadRectangle<TestModel> range) =>
            tree.Query(range)?.Select(element => element.userData).ToList() ?? new List<TestModel>();
    }
}
