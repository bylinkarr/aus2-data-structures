namespace Tester
{
    public class KdTestModel : TestModel
    {
        public KdTestModel(double b, double c) : base(b, c)
        {
        }

        public KdTestModel(TestModel anotherModel) : base(anotherModel)
        {
        }

        public override int CompareTo(TestModel other, int index)
        {
            double epsilon = 0.000000000000001;
            if (index == 0)
            {
                if (Math.Abs(this.B - other.B) < epsilon)
                {
                    return 0;
                }
                else if (this.B > other.B) return 1;
                else return -1;
            }
            else if (index == 1)
            {
                if (Math.Abs(this.C - other.C) < epsilon)
                {
                    return 0;
                }
                else if (this.C > other.C) return 1;
                else return -1;
            }
            else
            {
                Console.WriteLine("[TestinModel] >> Not found index in CompareTo , returning 0");
                return 0;
            }
        }
    }
}
