extern alias Quad2;
using Quad2Rectangle = Quad2::QuadTree.SimpleRect;

namespace Tester
{
    public class Quad2Tester : MainTester
    {
        private Quad2::QuadTree.QuadTree<Quad2TestModel> tree = null!;
        private double maxCoordinate;

        protected override void CreateTree(double maxCoordinate)
        {
            this.maxCoordinate = maxCoordinate;
            tree = new Quad2::QuadTree.QuadTree<Quad2TestModel>(maxCoordinate, maxCoordinate);
        }

        protected override TestModel CreateModel(double b, double c) => new Quad2TestModel(b, c);
        protected override void Insert(TestModel model) => tree.Insert((Quad2TestModel)model);
        protected override List<TestModel> Find(TestModel model) =>
            tree.GetObjectsInCell((Quad2TestModel)model).Where(record => record.EqualTo(model)).Cast<TestModel>().ToList();
        protected override List<TestModel> IntervalFind(TestModel lowerBound, TestModel upperBound) =>
            tree.GetNeighbourhood(new Quad2Rectangle(lowerBound.C, upperBound.C, lowerBound.B, upperBound.B))
                .Cast<TestModel>().ToList();
    }
}
