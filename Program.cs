using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace upr
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Car.MyCars = ReadWrite.ReadCars();
            Display.Menu();

            //promeni koito pravq za ...
        }
    }
}
