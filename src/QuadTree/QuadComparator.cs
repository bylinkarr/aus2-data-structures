using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace QuadTree
{
    public interface QuadComparator<T,TK>
        where TK : INumber<TK>
    {
        bool EqualTo(T other);
        bool IsInRangeX(RangeKey<TK> rangeX);
        bool IsInRangeY(RangeKey<TK> rangeY);
        bool InQuadrant(T lowerBound, T upperBound);

        bool Intersects(T other, RangeKey<TK> rangeX, RangeKey<TK> rangeY);

    }
}
