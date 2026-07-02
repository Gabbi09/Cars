using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;


namespace upr
{
    public class ReadWrite
    {
        static string _filePath = @"..\..\Data\Cars.txt";

        public static List<Car> ReadCars()
        {
            List<Car> cars = new List<Car>();
            string[] lines = File.ReadAllLines(_filePath); //ИЗИСКВА USING SYSTEM.IO;

            for (int i = 1; i < lines.Length; i++) //Прескачаме антетката която е i=0
            {
                string[] parts = lines[i].Split(',');


                //natikvame dannite ot faila vuv vremenni promenlivi
                string brand = parts[0];
                string model = parts[1];
                int year = int.Parse(parts[2]);
                int price = int.Parse(parts[3]);
                string owner = "";


                Car car = new Car(brand, model, year, price);
                cars.Add(car);// i posle go dobavqme v spisuka
            };

            return cars;// sled kato sme populnili spisu
        }

        public static void UpdateCarsFile()
        {
            string antetka = "Brand, Model, Year, Price, Owner";

            List<string> lines = new List<string>();
            lines.Add(antetka);

            foreach(Car c in Car.MyCars)
            {
                string info = c.CarInfoAsCSV();
                lines.Add(info);
            }

            File.WriteAllLines(_filePath, lines);
        }
    }
}
