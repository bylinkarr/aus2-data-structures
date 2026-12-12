namespace Tester
{
    public class Quad1TestModel : QuadTestModel
    {
        public Quad1TestModel(double b, double c) : base(b, c) { }
        public Quad1TestModel(TestModel model) : base(model) { }

        internal QuadTree.QuadTreeElement<TestModel> Element =>
            new QuadTree.QuadTreeElement<TestModel>(B, C, this);
    }
}
