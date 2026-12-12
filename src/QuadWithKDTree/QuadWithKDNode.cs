using KdTree;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace QuadWithKDTree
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

    public class QuadWithKDNode<T,TK> where T : QuadWithKDComparator<T,TK> 
                                where TK : INumber<TK>
    {
        public QuadWithKDNode(RangeKey<TK> xRange, RangeKey<TK> yRange, int depth = 0)
        {
            XRange = xRange;
            YRange = yRange;
            Children = new QuadWithKDNode<T,TK>[4];
            Depth = depth;
        }
        public int Depth { get; set; } = 0;

        public RangeKey<TK> XRange { get; }
        public RangeKey<TK> YRange { get; }
        public QuadWithKDNode<T,TK>?[] Children { get; set; } = new QuadWithKDNode<T,TK>?[4];
        public LinkedList<T>? Records { get; set; } = new LinkedList<T>();
        public KdTree<T> RecordsTree { get; set; } = new KdTree<T>(2);
    }
}
