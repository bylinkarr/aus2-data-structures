using QuadTree;

namespace Tester
{
    public class QuadTester : MainTester
    {
        private QuadTree<TestModel, double> tree = null!;

        protected override void CreateTree(double maxCoordinate)
        {
            tree = new QuadTree<TestModel, double>(new RangeKey<double>(0, maxCoordinate), new RangeKey<double>(0, maxCoordinate), 30);
        }

        protected override TestModel CreateModel(double b, double c)
        {
            return new QuadTestModel(b, c);
        }

        protected override void Insert(TestModel model)
        {
            tree.Insert(model);
        }

        protected override List<TestModel> Find(TestModel model)
        {
            return tree.Find(model);
        }

        protected override List<TestModel> IntervalFind(TestModel lowerBound, TestModel upperBound)
        {
            return tree.IntervalFind(lowerBound, upperBound);
        }
    }
}
