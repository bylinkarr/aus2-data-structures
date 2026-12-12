namespace Tester
{
    public class Kd1TestModel : KdTestModel
    {
        public Kd1TestModel(double b, double c) : base(b, c) { }
        public Kd1TestModel(TestModel model) : base(model) { }

        public static Comparer<TestModel>[] CreateComparers()
        {
            return new[]
            {
                Comparer<TestModel>.Create((a, b) => a.CompareTo(b, 0)),
                Comparer<TestModel>.Create((a, b) => a.CompareTo(b, 1))
            };
        }
    }
}
