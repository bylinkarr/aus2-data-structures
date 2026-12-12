using System;
using System.Collections.Generic;
using System.Text;

namespace KdTree
{
    public class KdNode<T> where T : IComparator<T>
    {
        public KdNode(T data, int depth)
        {
            Data = data;
            Depth = depth;
            Parent = null;
            LeftChild = null;
            RightChild = null;
            Duplicates = new List<T>();


        }
        public T Data { get; set; }
        public int Depth { get; set; }
        public KdNode<T>? Parent { get; set; }
        public KdNode<T>? LeftChild { get; set; }
        public KdNode<T>? RightChild { get; set; }
        public List<T> Duplicates { get; set; }


    }
}
