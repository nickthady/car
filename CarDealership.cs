using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class CarDealership
    {
         List<Car> list = new();

        public CarDealership() {
            list = FileManager.ReadFile("car.txt");
        }

        public  List<Car> SoldCars() {
            return list.Where(car => car.sold).ToList();
            
        }
        public  List<Car> CarsForSale()
        {
            return list.Where(car => car.sold==false).ToList();
        }
        public List<Car> CheapestCar()
        {
             

        }
        public Car MostExpCar()
        {

        }
    }
}
