namespace Tester
{
    public class Kd1Tester : MainTester
    {
        private DataStructures.KDTree.KDTree<TestModel> tree = null!;

        protected override void CreateTree(double maxCoordinate) =>
            tree = new DataStructures.KDTree.KDTree<TestModel>(Kd1TestModel.CreateComparers());
        protected override TestModel CreateModel(double b, double c) => new Kd1TestModel(b, c);
        protected override void Insert(TestModel model) => tree.Add(model);
        protected override List<TestModel> Find(TestModel model) => tree.FindAt(model).ToList();
        protected override List<TestModel> IntervalFind(TestModel lowerBound, TestModel upperBound) =>
            tree.FindRange(lowerBound, upperBound).ToList();
    }
}
