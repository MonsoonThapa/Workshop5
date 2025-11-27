namespace Task_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create objects of derived classes
            Laptop laptop = new Laptop("Dell", 1500);
            Smartphone phone = new Smartphone("Samsung", 500);

            // Call ShowInfo()
            laptop.ShowInfo();
            phone.ShowInfo();

            Console.ReadLine();
        }
    }
}