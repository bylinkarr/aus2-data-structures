using KdTree;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace NeupauerPeterAus2.Models
{
    public class KdGPSNode : IComparator<KdGPSNode>
    {
        public KdGPSNode(GPSPosition position,int id , BaseContainer? container)
        {
            WidthPosition = position.Width == 'N' ? position.WidthPosition : position.WidthPosition * (-1);
            LengthPosition = position.Length == 'E' ? position.LengthPosition : position.LengthPosition * (-1);
            BaseContainer = container;
            Id = id;
        }
        public double WidthPosition { get; set; }
        public double LengthPosition { get; set; }
        public BaseContainer? BaseContainer { get; set; }
        public int Id { get; set; }

        public int CompareTo(KdGPSNode other, int index)
        {
            double epsilon = 0.000000000000001;
            if (index == 0)
            {
                if (Math.Abs(this.WidthPosition - other.WidthPosition) < epsilon)
                {
                    return 0;
                }
                else if (this.WidthPosition > other.WidthPosition) return 1;
                else return -1;
            } else
            {
                if (Math.Abs(this.LengthPosition - other.LengthPosition) < epsilon)
                {
                    return 0;
                }
                else if (this.LengthPosition > other.LengthPosition) return 1;
                else return -1;
            }
        }

        public bool InInterval(KdGPSNode lowerBound, KdGPSNode upperBound)
        {
            return CompareTo(lowerBound, 0) >= 0 && CompareTo(upperBound, 0) <= 0
                && CompareTo(lowerBound, 1) >= 0 && CompareTo(upperBound, 1) <= 0;
        }

        public bool EqualTo(KdGPSNode other, bool specialIdentificator = false)
        {
            double epsilon = 0.000000000000001;

            if (specialIdentificator)
            {
                if (Math.Abs(this.WidthPosition - other.WidthPosition) < epsilon && Math.Abs(this.LengthPosition - other.LengthPosition) < epsilon && Id == other.Id)
                {
                    return true;
                }
                else return false;
            }
            else
            {
                if (Math.Abs(this.WidthPosition - other.WidthPosition) < epsilon && Math.Abs(this.LengthPosition - other.LengthPosition) < epsilon)
                {
                    return true;
                }
                else return false;
            }
        }
    }
}
