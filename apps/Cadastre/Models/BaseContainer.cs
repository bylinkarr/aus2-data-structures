using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeupauerPeterAus2.Models
{
    public  class BaseContainer
    {

        public  int Number { get; set; }
        public  string Desc { get; set; }
        public  GPSPosition GPSPosition1 { get; set; }
        public  GPSPosition GPSPosition2 { get; set; }
        public bool IsProperty { get; set; }
        public bool isProcessed { get; set; } = false;


    }
}
