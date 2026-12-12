using QuadTree;

namespace Tester
{
    public class QuadTestModel : TestModel
    {
        public QuadTestModel(double b, double c) : base(b, c)
        {
        }

        public QuadTestModel(TestModel anotherModel) : base(anotherModel)
        {
        }

        public override bool IsInRangeX(RangeKey<double> rangeX)
        {
            return CompareCoordinates(B, rangeX.Min) >= 0 && CompareCoordinates(B, rangeX.Max) <= 0;
        }

        public override bool IsInRangeY(RangeKey<double> rangeY)
        {
            return CompareCoordinates(C, rangeY.Min) >= 0 && CompareCoordinates(C, rangeY.Max) <= 0;
        }

        public override bool Intersects(TestModel other, RangeKey<double> rangeX, RangeKey<double> rangeY)
        {
            return CompareCoordinates(B, rangeX.Max) <= 0 && CompareCoordinates(other.B, rangeX.Min) >= 0
                && CompareCoordinates(C, rangeY.Max) <= 0 && CompareCoordinates(other.C, rangeY.Min) >= 0;
        }
    }
}
