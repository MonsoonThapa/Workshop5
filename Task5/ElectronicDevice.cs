using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_5
{
    public class ElectronicDevice
    {
        public string Brand { get; set; }
        public double Price { get; set; }

        public ElectronicDevice(string brand, double price)
        {
            Brand = brand;
            Price = price;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Price: {Price}");
        }
    }
}