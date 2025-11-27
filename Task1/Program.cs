
namespace Task1
    {
        class Program
        {
            static void Main(string[] args)
            {
                // Create a BankAccount object
                BankAccount account = new BankAccount("ACC12285", 1000);

                // Display account number
                Console.WriteLine("Account Number: " + account.AccountNumber);
                Console.WriteLine("Starting Balance: " + account.Balance);

                // Deposit money
                account.Deposit(4000);

                // Withdraw money
                account.Withdraw(2000);

                // Display remaining balance
                Console.WriteLine("Final Balance: " + account.Balance);
            }
        }

    }

    

