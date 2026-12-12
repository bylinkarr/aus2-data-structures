using KdTree;

namespace Tester
{
    public class KdTester : MainTester
    {
        private KdTree<TestModel> tree = null!;

        protected override void CreateTree(double maxCoordinate)
        {
            tree = new KdTree<TestModel>(2);
        }

        protected override TestModel CreateModel(double b, double c)
        {
            return new KdTestModel(b, c);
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
