using Task3.Task3;

namespace Task3
{
    class Program
    {
        static void Main(string[] args)
        {
            Printer printer = new Printer();

            printer.Print(30);                   // Calls Print(int)
            printer.Print("Repeated message", 5); // Calls Print(string, int)
        }
    }


}