using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace QuadTree
{
    public struct RangeKey<TK> where TK : INumber<TK>
    {
        public RangeKey(TK min , TK max)
        {
            if(min.CompareTo(max) > 0)
            {
                throw new ArgumentException("Min cannot be greater than Max");
            }
            Min = min;
            Max = max;
        }
        public TK Min { get; }
        public TK Max { get; }
    }

    public class QuadNode<T,TK> where T : QuadComparator<T,TK> 
                                where TK : INumber<TK>
    {
        public QuadNode(RangeKey<TK> xRange, RangeKey<TK> yRange, int depth = 0)
        {
            XRange = xRange;
            YRange = yRange;
            Children = new QuadNode<T,TK>[4];
            Depth = depth;
        }
        public int Depth { get; set; } = 0;

        public RangeKey<TK> XRange { get; }
        public RangeKey<TK> YRange { get; }
        public QuadNode<T,TK>?[] Children { get; set; } = new QuadNode<T,TK>?[4];
        public LinkedList<T>? Records { get; set; } = new LinkedList<T>();
    }
}
