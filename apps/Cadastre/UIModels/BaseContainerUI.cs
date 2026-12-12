using NeupauerPeterAus2.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;

namespace NeupauerPeterAus2.UIModels
{
    public class BaseContainerUI
    {
        public BaseContainerUI(BaseContainer container)
        {
            GPSPosition1 = container.GPSPosition1.GetString();
            GPSPosition2 = container.GPSPosition2.GetString();
            Number = container.Number.ToString();
            Desc = container.Desc;
            Type = container.IsProperty ? "Nehnutelnost" : "Parcela";
            if (container.IsProperty)
            {
                Property property = container as Property;
                foreach (Parcel item in property.Parcels)
                {
                    if (item != null)
                        Zoznam += $"{item.Number} > {item.GPSPosition1.GetString()} > {item.GPSPosition2.GetString()} > {item.Desc}, ";
                    else
                        property.Parcels.Remove(item);
                }
            }
            else
            {
                Parcel parcel = container as Parcel;
                foreach (Property item in parcel.Properties)
                {
                    if (item != null)
                        Zoznam+=$"{item.Number} > {item.GPSPosition1.GetString()} > {item.GPSPosition2.GetString()} > {item.Desc}, ";
                    else
                        parcel.Properties.Remove(item);
                }
            }
        }
        public string Number { get; set; }
        public string Desc { get; set; }
        public string GPSPosition1 { get; set; }
        public string GPSPosition2 { get; set; }
        public string Type { get; set; }
        public string Zoznam{ get; set; }
    }
}
