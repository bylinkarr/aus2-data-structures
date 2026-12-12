
namespace Tester
{
    public class QuadWithKdTester : MainTester
    {
        private QuadWithKDTree.QuadWithKDTree<QuadWithKdTestModel, double> tree = null!;

        protected override void CreateTree(double maxCoordinate) =>
            tree = new QuadWithKDTree.QuadWithKDTree<QuadWithKdTestModel, double>(
                new QuadWithKDTree.RangeKey<double>(0, maxCoordinate), new QuadWithKDTree.RangeKey<double>(0, maxCoordinate),30);
        protected override TestModel CreateModel(double b, double c) => new QuadWithKdTestModel(b, c);
        protected override void Insert(TestModel model) => tree.Insert((QuadWithKdTestModel)model);
        protected override List<TestModel> Find(TestModel model) =>
            tree.Find((QuadWithKdTestModel)model).Cast<TestModel>().ToList();
        protected override IReadOnlyList<TestModel> IntervalFind(TestModel lowerBound, TestModel upperBound) =>
            tree.IntervalFind((QuadWithKdTestModel)lowerBound, (QuadWithKdTestModel)upperBound);
    }
}
