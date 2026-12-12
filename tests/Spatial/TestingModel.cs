namespace Tester
{
    public abstract class TestModel : KdTree.IComparator<TestModel>, QuadTree.QuadComparator<TestModel, double>
    {
        protected TestModel(double b, double c)
        {
            B = b;
            C = c;
        }

        protected TestModel(TestModel anotherModel) : this(anotherModel.B, anotherModel.C)
        {
        }

        public double B { get; set; }
        public double C { get; set; }

        public virtual int CompareTo(TestModel other, int index)
        {
            throw new NotSupportedException("This model does not support KD comparison.");
        }

        public bool EqualTo(TestModel other, bool specialIdentificator = false)
        {
            return CompareCoordinates(B, other.B) == 0 && CompareCoordinates(C, other.C) == 0;
        }

        protected static int CompareCoordinates(double value, double other)
        {
            double epsilon = 0.000000000000001;
            if (Math.Abs(value - other) < epsilon)
            {
                return 0;
            }
            else if (value > other) return 1;
            else return -1;
        }

        bool QuadTree.QuadComparator<TestModel, double>.EqualTo(TestModel other)
        {
            return EqualTo(other);
        }

        public bool InInterval(TestModel lowerBound, TestModel upperBound)
        {
            return CompareCoordinates(B, lowerBound.B) >= 0 && CompareCoordinates(B, upperBound.B) <= 0
                && CompareCoordinates(C, lowerBound.C) >= 0 && CompareCoordinates(C, upperBound.C) <= 0;
        }

        public bool InQuadrant(TestModel lowerBound, TestModel upperBound)
        {
            return InInterval(lowerBound, upperBound);
        }

        public virtual bool IsInRangeX(QuadTree.RangeKey<double> rangeX)
        {
            throw new NotSupportedException("This model does not support Quad comparison.");
        }

        public virtual bool IsInRangeY(QuadTree.RangeKey<double> rangeY)
        {
            throw new NotSupportedException("This model does not support Quad comparison.");
        }

        public virtual bool Intersects(TestModel other, QuadTree.RangeKey<double> rangeX, QuadTree.RangeKey<double> rangeY)
        {
            throw new NotSupportedException("This model does not support Quad comparison.");
        }
    }
}
