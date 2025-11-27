using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_5
{
    public class Laptop : ElectronicDevice
    {
        public Laptop(string brand, double price) : base(brand, price)
        {
        }

        public void TurnOnBattery()
        {
            Console.WriteLine("Laptop battery is now ON.");
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine("Type: Laptop");
        }
    }
}