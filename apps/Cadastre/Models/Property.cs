using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace NeupauerPeterAus2.Models
{
    public class Property : BaseContainer
    {
        public Property(int propertyNumber, string desc, GPSPosition gpsPosition1, GPSPosition gpsPosition2, bool isProperty) 
        {
            Number = propertyNumber;
            Desc = desc;
            GPSPosition1 = gpsPosition1;
            GPSPosition2 = gpsPosition2;
            IsProperty = isProperty;

        }
        public List<Parcel> Parcels { get; set; } = [];

    }
}
