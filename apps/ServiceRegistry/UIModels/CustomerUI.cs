using NeupauerPeterAUS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeupauerPeterAUS.UIModels
{
    public class CustomerUI
    {

        public CustomerUI(Customer customer) 
        { 
            Name = customer.Name;
            SurName = customer.SurName;
            ECV = customer.ECV;
            ID = customer.Id;
            for(int i = 0; i < customer.ValidCount; i++)
            {
                ServiceVisit.Add(new ServiceVisitUI(customer.ServiceVisit[i],i+1));
            }

        }
        public string Name { get; set; } = "";
        public string SurName { get; set; } = "";
        public string ECV { get; set; } = "";
        public int ID { get; set; } = 0;
        public List<ServiceVisitUI> ServiceVisit { get; set; } = new List<ServiceVisitUI>();
        public bool ChangedECV = false;
        public string OldEcv = "";
    }
}
