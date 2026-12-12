namespace Tester
{
    public class Kd3Tester : MainTester
    {
        private readonly List<KeyValuePair<KDTree.Key<double>, TestModel>> records = new();
        private KDTree.ITree<double, TestModel>? tree;

        protected override void CreateTree(double maxCoordinate)
        {
            records.Clear();
            tree = null;
        }

        protected override TestModel CreateModel(double b, double c) => new Kd3TestModel(b, c);

        protected override void Insert(TestModel model)
        {
            // This implementation has no incremental insertion API.
            records.Add(new KeyValuePair<KDTree.Key<double>, TestModel>(((Kd3TestModel)model).Key, model));
            tree = null;
        }

        protected override List<TestModel> Find(TestModel model) => IntervalFind(model, model);

        protected override List<TestModel> IntervalFind(TestModel lowerBound, TestModel upperBound)
        {
            tree ??= KDTree.TreeBuilder.Build(Comparer<double>.Create((a, b) =>
            {
                double epsilon = 0.000000000000001;
                if (Math.Abs(a - b) < epsilon)
                {
                    return 0;
                }
                else if (a > b) return 1;
                else return -1;
            }), records);
            return tree.Search(((Kd3TestModel)lowerBound).Key, ((Kd3TestModel)upperBound).Key).ToList();
        }
    }
}
