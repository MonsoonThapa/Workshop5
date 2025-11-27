using Task2.Task2;

namespace Task2
{

    class Program
    {
        static void Main(string[] args)
        {
            // Create Car object
            Car car = new Car()
            {
                Brand = "Tesla",
                Speed = 160,
                Seats = 6
            };

            // Create Motorcycle object
            Motorcycle bike = new Motorcycle()
            {
                Brand = "Honda",
                Speed = 180,
                HasCarrier = true
            };

            // Demonstrate base class methods + overridden methods
            Console.WriteLine("=== Car Info ===");
            car.Start();
            car.DisplayInfo();
            car.Stop();

            Console.WriteLine("\n=== Motorcycle Info ===");
            bike.Start();
            bike.DisplayInfo();
            bike.Stop();
        }
    }

}