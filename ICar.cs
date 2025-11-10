using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal interface ICar : IVehicle
    {
        public string vin { get; set; }
        public int wheelCount { get; set; }
        public string make { get; set; }
        public string model { get; set; }

    }
}
