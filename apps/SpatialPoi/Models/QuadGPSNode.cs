using System;

namespace Sem1_Neupauer.Models
{
    public class QuadGPSNode : QuadTree.QuadComparator<QuadGPSNode, double>
    {
        public QuadGPSNode(POI poi)
        {
            POI = poi;
            Latitude = poi.Position.Latitude;
            Longitude = poi.Position.Longitude;
        }

        public QuadGPSNode(GPSPosition position)
        {
            Latitude = position.Latitude;
            Longitude = position.Longitude;
        }

        public POI POI { get; }
        public double Latitude { get; }
        public double Longitude { get; }

        private static int CompareCoordinates(double first, double second)
        {
            const double epsilon = 0.000000000000001;
            if (Math.Abs(first - second) < epsilon)
            {
                return 0;
            }

            if (first > second) return 1;
            else return -1;
        }

        public bool EqualTo(QuadGPSNode other)
        {
            if (CompareCoordinates(Longitude, other.Longitude) == 0 && CompareCoordinates(Latitude, other.Latitude) == 0)
            {
                return true;
            }
            else return false;
        }

        public bool IsInRangeX(QuadTree.RangeKey<double> rangeX)
        {
            if (CompareCoordinates(Longitude, rangeX.Min) >= 0 && CompareCoordinates(Longitude, rangeX.Max) <= 0)
            {
                return true;
            }
            else return false;
        }

        public bool IsInRangeY(QuadTree.RangeKey<double> rangeY)
        {
            if (CompareCoordinates(Latitude, rangeY.Min) >= 0 && CompareCoordinates(Latitude, rangeY.Max) <= 0)
            {
                return true;
            }
            else return false;
        }

        public bool InQuadrant(QuadGPSNode lowerBound, QuadGPSNode upperBound)
        {
            if (CompareCoordinates(Longitude, lowerBound.Longitude) >= 0 && CompareCoordinates(Longitude, upperBound.Longitude) <= 0 && CompareCoordinates(Latitude, lowerBound.Latitude) >= 0 && CompareCoordinates(Latitude, upperBound.Latitude) <= 0)
            {
                return true;
            }
            else return false;
        }

        // Tento bod je dolna hranica, other je horna hranica.
        public bool Intersects(QuadGPSNode other, QuadTree.RangeKey<double> rangeX, QuadTree.RangeKey<double> rangeY)
        {
            if (CompareCoordinates(Longitude, rangeX.Max) <= 0 && CompareCoordinates(other.Longitude, rangeX.Min) >= 0 && CompareCoordinates(Latitude, rangeY.Max) <= 0 && CompareCoordinates(other.Latitude, rangeY.Min) >= 0)
            {
                return true;
            }
            else return false;
        }
    }
}
