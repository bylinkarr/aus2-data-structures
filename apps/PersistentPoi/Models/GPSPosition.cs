namespace Sem2_Neupauer.Models
{
    public class GPSPosition
    {
        private double latitude;
        private double longitude;

        public GPSPosition(double latitude, double longitude)
        {
            Latitude = latitude;
            Longitude = longitude;
        }

        public GPSPosition(GPSPosition position)
        {
            Latitude = position.Latitude;
            Longitude = position.Longitude;
        }

        public double Latitude
        {
            get { return latitude; }
            set { latitude = System.Math.Round(value, 5); }
        }

        public double Longitude
        {
            get { return longitude; }
            set { longitude = System.Math.Round(value, 5); }
        }
    }
}
