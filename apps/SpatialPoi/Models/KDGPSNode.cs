using System;

namespace Sem1_Neupauer.Models
{
    public class KDGPSNode : KdTree.IComparator<KDGPSNode>
    {
        public KDGPSNode(POI poi)
        {
            POI = poi;
            Latitude = poi.Position.Latitude;
            Longitude = poi.Position.Longitude;
        }

        public KDGPSNode(GPSPosition position)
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

        public int CompareTo(KDGPSNode other, int index)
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

        public bool EqualTo(KDGPSNode other, bool specialIdentificator = false)
        {
            bool samePosition = CompareCoordinates(Longitude, other.Longitude) == 0 && CompareCoordinates(Latitude, other.Latitude) == 0;
            if (samePosition && (!specialIdentificator || (POI != null && other.POI != null && POI.Id == other.POI.Id)))
            {
                return true;
            }
            else return false;
        }

        public bool InInterval(KDGPSNode lowerBound, KDGPSNode upperBound)
        {
            if (CompareCoordinates(Longitude, lowerBound.Longitude) >= 0 && CompareCoordinates(Longitude, upperBound.Longitude) <= 0 && CompareCoordinates(Latitude, lowerBound.Latitude) >= 0 && CompareCoordinates(Latitude, upperBound.Latitude) <= 0)
            {
                return true;
            }
            else return false;
        }
    }
}
