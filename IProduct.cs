using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal interface IProduct
    {
        public int price { get; set; }
        public bool sold { get; set; }
        public void Sell();
    }
    
}
