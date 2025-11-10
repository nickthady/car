using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Car : ICar, IProduct
    {
        public string vin { get; set; }
        public int wheelCount { get; set; }
        public string make { get; set; }
        public string model { get; set; }
        public int speed { get; set; }
        public int weight { get; set; }
        public int power { get; set; }
        public int price { get; set; }
        public bool sold { get; set; }
        
        

        public void Sell()
        {
            
        }
        public Car(string[] temp)
        {
            vin = temp[0].ToString();
            wheelCount = int.Parse(temp[1]);
            make = temp[2].ToString();
            model = temp[3].ToString();
            speed = int.Parse(temp[4]);
            weight = int.Parse(temp[5]);
            power = int.Parse(temp[6]);
            price = int.Parse(temp[7]);
            if (Convert.ToBoolean(temp[8]) == true)
            {
                sold = true;
            }
            else
            {
                sold = false;
            }
          
        }

        public override string ToString()
        {
            return make + " " + model;
        }

    }
}
