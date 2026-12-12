
namespace Tester
{
    public class QuadWithKdTestModel : KdTestModel,
        QuadWithKDTree.QuadWithKDComparator<QuadWithKdTestModel, double>
    {
        public QuadWithKdTestModel(double b, double c) : base(b, c) { }
        public QuadWithKdTestModel(TestModel model) : base(model) { }

        public int CompareTo(QuadWithKdTestModel other, int index) => base.CompareTo(other, index);
        public bool EqualTo(QuadWithKdTestModel other, bool specialIdentificator = false) =>
            base.EqualTo(other, specialIdentificator);
        public bool EqualTo(QuadWithKdTestModel other) => base.EqualTo(other);
        public bool InInterval(QuadWithKdTestModel lowerBound, QuadWithKdTestModel upperBound) =>
            base.InInterval(lowerBound, upperBound);
        public bool InQuadrant(QuadWithKdTestModel lowerBound, QuadWithKdTestModel upperBound) =>
            base.InQuadrant(lowerBound, upperBound);
        public bool IsInRangeX(QuadWithKDTree.RangeKey<double> range) =>
            CompareCoordinates(B, range.Min) >= 0 && CompareCoordinates(B, range.Max) <= 0;
        public bool IsInRangeY(QuadWithKDTree.RangeKey<double> range) =>
            CompareCoordinates(C, range.Min) >= 0 && CompareCoordinates(C, range.Max) <= 0;
        public bool Intersects(QuadWithKdTestModel other, QuadWithKDTree.RangeKey<double> rangeX, QuadWithKDTree.RangeKey<double> rangeY) =>
            CompareCoordinates(B, rangeX.Max) <= 0 && CompareCoordinates(other.B, rangeX.Min) >= 0
            && CompareCoordinates(C, rangeY.Max) <= 0 && CompareCoordinates(other.C, rangeY.Min) >= 0;
    }
}
