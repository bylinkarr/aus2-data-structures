using System;
using System.Collections.Generic;
using System.Text;

namespace KdTree
{
    public interface IComparator<T>
    {
        int CompareTo(T other, int index);
        bool EqualTo(T other, bool specialIdentificator = false);
        bool InInterval(T lowerBound, T upperBound);

    }
}
