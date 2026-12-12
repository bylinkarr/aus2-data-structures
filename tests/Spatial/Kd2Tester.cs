namespace Tester
{
    public class Kd2Tester : MainTester
    {
        private Classes.structures.KDTree<TestModel> tree = null!;

        protected override void CreateTree(double maxCoordinate) =>
            tree = new Classes.structures.KDTree<TestModel>(2, (a, b, index) => a.CompareTo(b, index));
        protected override TestModel CreateModel(double b, double c) => new Kd2TestModel(b, c);
        protected override void Insert(TestModel model) => tree.Insert(model);
        protected override List<TestModel> Find(TestModel model) => tree.Find(model) ?? new List<TestModel>();
        protected override List<TestModel> IntervalFind(TestModel lowerBound, TestModel upperBound) =>
            tree.RangeFind(lowerBound, upperBound) ?? new List<TestModel>();
    }
}
