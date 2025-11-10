namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Car auto = new();
            List<ICar> cars = new();
            CarDealership car = new CarDealership();
            Console.WriteLine(String.Join("\n" , car.SoldCars()));
            Console.WriteLine((String.Join("\n", car.CarsForSale())));
        }
    }
}
