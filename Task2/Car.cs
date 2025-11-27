
namespace Task2
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace Task2
    {
        public class Car : Vehicle
        {
            public int Seats { get; set; }

            public override void DisplayInfo()
            {
                base.DisplayInfo();   // Reuse base class logic
                Console.WriteLine($"Seats: {Seats}");
            }
        }

    }
    
    }

