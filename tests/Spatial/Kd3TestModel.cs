namespace Tester
{
    public class Kd3TestModel : KdTestModel
    {
        public Kd3TestModel(double b, double c) : base(b, c) { }
        public Kd3TestModel(TestModel model) : base(model) { }

        public KDTree.Key<double> Key => new KDTree.Key<double>(new[] { B, C });
    }
}
