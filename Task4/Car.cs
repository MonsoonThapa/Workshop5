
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
        public class Car : Vehicle
        {
            public override void StartEngine()
            {
                Console.WriteLine("The car engine was started.");
            }

            public override void StopEngine()
            {
                Console.WriteLine("Car engine stopped.");
            }
        }
    }
    
    }

