using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal interface IVehicle
    {
        public int speed { get; set; }
        public int weight { get; set; }
        public int power { get; set; }
    }
}
