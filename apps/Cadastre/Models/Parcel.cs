using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace NeupauerPeterAus2.Models
{
    public class Parcel : BaseContainer
    {
        public Parcel(int parcelNumber, string desc, GPSPosition gpsPosition1, GPSPosition gpsPosition2, bool isProperty)
        {
            Number = parcelNumber;
            Desc = desc; 
            GPSPosition1 = gpsPosition1;
            GPSPosition2 = gpsPosition2;   
            IsProperty = isProperty;
        }
        public  List<Property> Properties { get; set; } = [];

    }
}
