using KdTree;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeupauerPeterAus2.Tester
{
    public class TestingModel : IComparator<TestingModel>
    {
        public TestingModel(string a, int b, int c)
        {
            A = a;
            B = b;
            C = c;

        }
        public TestingModel(TestingModel anotherModel)
        {
            A = anotherModel.A;
            B = anotherModel.B;
            C = anotherModel.C;
        }
        public string A { get; set; }
        public int B { get; set; }
        public int C { get; set; }

        public int CompareTo(TestingModel other, int index)
        {
            switch (index)
            {
                case 0:
                    if (this.B > other.B) return 1;
                    else if (this.B == other.B)
                    {
                        return 0;
                    }
                    else return -1;
                case 1:
                    if (this.C > other.C) return 1;
                    else if (this.C == other.C)
                    {
                        return 0;
                    }
                    else return -1;
                default:
                    Console.WriteLine("[TestinModel] >> Not found index in CompareTo , returning 0");
                    return 0;
            }
        }

        public bool InInterval(TestingModel lowerBound, TestingModel upperBound)
        {
            return B >= lowerBound.B && B <= upperBound.B
                && C >= lowerBound.C && C <= upperBound.C;
        }

        public bool EqualTo(TestingModel other, bool specialIdentificator = false)
        {

            if (specialIdentificator)
            {
                if (String.Compare(other.A, this.A) == 0 && this.B == other.B && this.C == other.C)
                {
                    return true;
                }
                else return false;
            }
            else
            {
                if (this.B == other.B && this.C == other.C)
                {
                    return true;
                }
                else return false;
            }
        }


    }
}
