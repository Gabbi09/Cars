using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace upr
{
    public class Car
    {
        public static List<Car> MyCars = new List<Car>();

        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public int Price { get; set; }
        public string Owner { get; set; }

        public Car (string brand, string model, int year, int price)
        {
            Brand = brand;
            Model = model;
            Year = year;
            Price = price;
            Owner = "---";
        }

        public static void AddNewCar()
        {
            Console.Write($"Brand: ");
            string brand = Console.ReadLine();

            Console.Write($"Model: ");
            string model = Console.ReadLine();

            Console.Write($"Godina na proizvodstvo: ");
            int year =int.Parse(Console.ReadLine());

            Console.Write($"Cena: ");
            int price =int.Parse(Console.ReadLine());

            Car newCar = new Car(brand, model, year, price);

            MyCars.Add(newCar);

            ReadWrite.UpdateCarsFile();




        }
        public static void ShowCars()
        {
            Car.MyCars = ReadWrite.ReadCars();
            Console.WriteLine(" = = = Spisuk na kolite v sklada = = =");

            foreach(Car c in MyCars)
            {
                string info = $"{c.Brand.PadRight(12)} {c.Model.PadRight(10)} {c.Year}" +
                    $"{c.Price.ToString().PadLeft(10)} owner: {c.Owner}";
                Console.WriteLine(info);
            }
        }
        public static void SellCar()
        {
            ShowCars();
            Console.WriteLine("Molq izberete kola ot spisuka");
            int choose = int.Parse(Console.ReadLine());

            if (choose<1 || choose > MyCars.Count - 1)
            {
                Console.WriteLine("nekorekten izbor, molq opitaite pak");
                return;
            }

            Car chosenCar = MyCars[choose - 1];
            Console.WriteLine("vuvedete imene na sobstvenika i");
            string ownerName = Console.ReadLine();

            chosenCar.Owner = ownerName;
            ReadWrite.UpdateCarsFile();
        }

        public string CarInfoAsCSV()
        {
            string info = $"{Brand},{Model},{Year},{Price},{Owner}";
            return info;
        }
    }
}
