using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeupauerPeterAus2.Models
{
    public class GPSPosition
    {
        public GPSPosition(char width, double widthPosition, char length, double lengthPosition)
        {
            Width = width;
            WidthPosition = widthPosition;
            Length = length;
            LengthPosition = lengthPosition;
        }

        public GPSPosition(GPSPosition gps)
        {
            Width = gps.Width;
            WidthPosition = gps.WidthPosition;
            Length = gps.Length;
            LengthPosition = gps.LengthPosition;
        }
        public char Width { get; set; }
        public double WidthPosition { get; set; }
        public char Length { get; set; }
        public double LengthPosition { get; set; }

        public string GetString()
        {
            return $"{Width} {WidthPosition}; {Length} {LengthPosition}";

        }

        public string GetStringDiff()
        {
            return $"{(Width == 'S' ? "-" : "")}{WidthPosition};{(Length == 'W' ? "-" : "")}{LengthPosition}";

        }
    }
}
