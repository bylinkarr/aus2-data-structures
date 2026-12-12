extern alias Quad2;

namespace Tester
{
    public class Quad2TestModel : QuadTestModel, Quad2::QuadTree.IQTstoreable
    {
        public Quad2TestModel(double b, double c) : base(b, c) { }
        public Quad2TestModel(TestModel model) : base(model) { }

        public Quad2::QuadTree.Coordinates Coords => new Quad2::QuadTree.Coordinates { X = B, Y = C };
    }
}
