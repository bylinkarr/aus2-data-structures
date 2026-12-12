namespace Tester
{
    public class Quad3TestModel : QuadTestModel, QuadTreePoint.IQuadTreeData
    {
        public Quad3TestModel(double b, double c) : base(b, c) { }
        public Quad3TestModel(TestModel model) : base(model) { }

        public double X => B;
        public double Y => C;

        // QuadTree3 stores unique coordinates; retain all original records at that point.
        internal List<TestModel> Records { get; } = new List<TestModel>();
    }
}
