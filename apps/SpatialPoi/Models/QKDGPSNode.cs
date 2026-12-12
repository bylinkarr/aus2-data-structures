using System;

namespace Sem1_Neupauer.Models
{
    public class QKDGPSNode : QuadWithKDTree.QuadWithKDComparator<QKDGPSNode, double>
    {
        public QKDGPSNode(POI poi)
        {
            POI = poi;
            Latitude = poi.Position.Latitude;
            Longitude = poi.Position.Longitude;
        }

        public QKDGPSNode(GPSPosition position)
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

        public int CompareTo(QKDGPSNode other, int index)
        {
            if (index == 0)
            {
                return CompareCoordinates(Longitude, other.Longitude);
            }

            if (index == 1)
            {
                return CompareCoordinates(Latitude, other.Latitude);
            }

            throw new ArgumentOutOfRangeException(nameof(index));
        }

        public bool EqualTo(QKDGPSNode other)
        {
            if (CompareCoordinates(Longitude, other.Longitude) == 0 && CompareCoordinates(Latitude, other.Latitude) == 0)
            {
                return true;
            }
            else return false;
        }

        public bool EqualTo(QKDGPSNode other, bool specialIdentificator = false)
        {
            bool samePosition = CompareCoordinates(Longitude, other.Longitude) == 0 && CompareCoordinates(Latitude, other.Latitude) == 0;
            if (samePosition && (!specialIdentificator || (POI != null && other.POI != null && POI.Id == other.POI.Id)))
            {
                return true;
            }
            else return false;
        }

        public bool InInterval(QKDGPSNode lowerBound, QKDGPSNode upperBound)
        {
            if (CompareCoordinates(Longitude, lowerBound.Longitude) >= 0 && CompareCoordinates(Longitude, upperBound.Longitude) <= 0 && CompareCoordinates(Latitude, lowerBound.Latitude) >= 0 && CompareCoordinates(Latitude, upperBound.Latitude) <= 0)
            {
                return true;
            }
            else return false;
        }

        public bool IsInRangeX(QuadWithKDTree.RangeKey<double> rangeX)
        {
            if (CompareCoordinates(Longitude, rangeX.Min) >= 0 && CompareCoordinates(Longitude, rangeX.Max) <= 0)
            {
                return true;
            }
            else return false;
        }

        public bool IsInRangeY(QuadWithKDTree.RangeKey<double> rangeY)
        {
            if (CompareCoordinates(Latitude, rangeY.Min) >= 0 && CompareCoordinates(Latitude, rangeY.Max) <= 0)
            {
                return true;
            }
            else return false;
        }

        public bool InQuadrant(QKDGPSNode lowerBound, QKDGPSNode upperBound)
        {
            if (InInterval(lowerBound, upperBound))
            {
                return true;
            }
            else return false;
        }

        // Tento bod je dolna hranica, other je horna hranica.
        public bool Intersects(QKDGPSNode other, QuadWithKDTree.RangeKey<double> rangeX, QuadWithKDTree.RangeKey<double> rangeY)
        {
            if (CompareCoordinates(Longitude, rangeX.Max) <= 0 && CompareCoordinates(other.Longitude, rangeX.Min) >= 0 && CompareCoordinates(Latitude, rangeY.Max) <= 0 && CompareCoordinates(other.Latitude, rangeY.Min) >= 0)
            {
                return true;
            }
            else return false;
        }
    }
}
