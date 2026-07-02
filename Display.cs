using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace upr
{
    public class Display
    {
        public static void Menu()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n=== Моля изберете ===");
            Console.ResetColor();

            Console.WriteLine("1) Dobavi nova kola");
            Console.WriteLine("2) Pokaji informaciq za kolite");
            Console.WriteLine("3) prodai kola na sobstvenika");
      

            Console.WriteLine("5) Изход");

            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.Write("Вашият избор:");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Magenta;
            int choose = int.Parse(Console.ReadLine());
            Console.ResetColor();

            switch (choose)
            {
                case 1: Car.AddNewCar(); break;
                case 2: Car.ShowCars(); break;
                case 3: Car.SellCar(); break;     
                default: Environment.Exit(0); break;
            }

            Menu();
        }
    }
}
