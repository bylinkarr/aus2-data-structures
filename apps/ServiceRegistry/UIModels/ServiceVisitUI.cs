using NeupauerPeterAUS.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NeupauerPeterAUS.UIModels
{
    public class ServiceVisitUI
    {
        public ServiceVisitUI(string date, double price, string desc) 
        {
            Date = DateTime.ParseExact(date, "dd/MM/yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
            Price = price;
            Desc = desc;
        }

        public ServiceVisitUI(ServiceVisit anotherModel, int position)
        {
            Date = DateTimeOffset.FromUnixTimeSeconds(anotherModel.VisitDate).UtcDateTime;
            Price = Math.Round(anotherModel.Price,2);
            for (int i = 0; i < anotherModel.ValidCount; i++)
            {
                Desc += anotherModel.Desc[i] + " ";
            }

            Position = position;
        }
        public DateTime Date { get; set; } 
       public double Price { get; set; }  = 0.0;
       public string Desc { get; set; } = "";
       
       public int Position {  get; set; }
    }
}
