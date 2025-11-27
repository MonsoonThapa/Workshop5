
    namespace Task1
    {
        public class BankAccount
        {
            // Private fields
            private string accountNumber;
            private double balance;

            // Public property (Read-only)
            public string AccountNumber
            {
                get { return accountNumber; }
            }

            // Public property with private setter
            public double Balance
            {
                get { return balance; }
                private set
                {
                    if (value <= 0)
                    {
                        throw new Exception("Balance must be greater than 0.");
                    }
                    balance = value;
                }
            }

            // Constructor
            public BankAccount(string accountNumber, double initialBalance)
            {
                this.accountNumber = accountNumber;

                if (initialBalance <= 0)
                    throw new Exception("Initial balance must be greater than 0.");

                this.balance = initialBalance;
            }

            // Deposit method
            public void Deposit(double amount)
            {
                if (amount <= 0)
                {
                    Console.WriteLine("Deposit amount must be greater than 0.");
                    return;
                }

                balance += amount;
                Console.WriteLine($"Deposited: {amount}. New Balance: {balance}");
            }

            // Withdraw method
            public void Withdraw(double amount)
            {
                if (amount <= 0)
                {
                    Console.WriteLine("Withdraw amount must be greater than 0.");
                    return;
                }

                if (amount > balance)
                {
                    Console.WriteLine("Insufficient funds.");
                    return;
                }

                balance -= amount;
                Console.WriteLine($"Withdrawn: {amount}. Remaining Balance: {balance}");
            }
        }

    }
    
    

