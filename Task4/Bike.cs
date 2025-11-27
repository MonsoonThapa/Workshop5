
namespace Task4
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using Task4.Task4_Abstraction;

    namespace Task4
    {
        public class Bike : Vehicle
        {
            public override void StartEngine()
            {
                Console.WriteLine("Bike engine was started.");
            }

            public override void StopEngine()
            {
                Console.WriteLine("Bike engine stopped.");
            }
        }
    }
    
    }

