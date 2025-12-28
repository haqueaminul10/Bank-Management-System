using System;

namespace BankManagementSystem
{
    class BankAccount
    {
        int userId;
        string name;
        string email;
        string accountNo;
        string accountType;
        double balance;

        public void Accept()
        {
            Console.Write("Enter UserId: ");
            userId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Name: ");
            name = Console.ReadLine();

            Console.Write("Enter Email: ");
            email = Console.ReadLine();
            accountNo = GenerateAccountNumber();

            balance = 0; 
        }

        private string GenerateAccountNumber()
        {
            Random rand = new Random();
            return rand.Next(100000, 999999).ToString();
        }

        public void SetAccountType(int choice)
        {
            switch (choice)
            {
                case 1:
                    accountType = "Savings";
                    break;
                case 2:
                    accountType = "Current";
                    break;
                case 3:
                    accountType = "Fixed";
                    break;
                default:
                    accountType = "Unknown";
                    break;
            }
        }

        public void Display()
        {
            Console.WriteLine($"\n=== User Information ===");
            Console.WriteLine($"User Id: {userId}");
            Console.WriteLine($"User Name: {name}");
            Console.WriteLine($"User Email: {email}");
            Console.WriteLine($"Account Number: {accountNo}");
            Console.WriteLine($"Account Type: {accountType}");
            Console.WriteLine($"Balance: {balance:C}"); 

        // Deposit money
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"Successfully deposited {amount:C}. Current balance: {balance:C}");
            }
            else
            {
                Console.WriteLine("Deposit amount must be positive!");
            }
        }

        
        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdraw amount must be positive!");
            }
            else if (amount > balance)
            {
                Console.WriteLine("Insufficient balance!");
            }
            else
            {
                balance -= amount;
                Console.WriteLine($"Successfully withdrawn {amount:C}. Current balance: {balance:C}");
            }
        }

        
        public void CheckBalance()
        {
            Console.WriteLine($"Your current balance is: {balance:C}");
        }
    }

    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== Bank Management System ===\n");

            Console.WriteLine("Do you have a bank account?");
            Console.WriteLine("1. Yes");
            Console.WriteLine("2. No");
            Console.Write("Select Number: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            BankAccount account = null;

            if (choice == 2)
            {
                Console.WriteLine("\nSelect account type for new account:");
                Console.WriteLine("1. Savings");
                Console.WriteLine("2. Current");
                Console.WriteLine("3. Fixed");

                Console.Write("Select Account Type: ");
                int accTypeChoice = Convert.ToInt32(Console.ReadLine());

                // Open Account
                account = new BankAccount();
                account.SetAccountType(accTypeChoice);
                account.Accept();
                account.Display();
            }
            else if (choice == 1)
            {
                Console.WriteLine($"Welcome! Please enter your account number: ");
                string accNum = Console.ReadLine();
                // In a real system, you would fetch account by account number
                account = new BankAccount();
                account.Accept(); // for demo purpose, input user details again
            }

            if (account != null)
            {
                while (true)
                {
                    Console.WriteLine("\nSelect an option:");
                    Console.WriteLine("1. Deposit");
                    Console.WriteLine("2. Withdraw");
                    Console.WriteLine("3. Check Balance");
                    Console.WriteLine("4. Exit");
                    Console.Write("Choice: ");
                    int action = Convert.ToInt32(Console.ReadLine());

                    switch (action)
                    {
                        case 1:
                            Console.Write("Enter amount to deposit: ");
                            double dep = Convert.ToDouble(Console.ReadLine());
                            account.Deposit(dep);
                            break;
                        case 2:
                            Console.Write("Enter amount to withdraw: ");
                            double wd = Convert.ToDouble(Console.ReadLine());
                            account.Withdraw(wd);
                            break;
                        case 3:
                            account.CheckBalance();
                            break;
                        case 4:
                            Console.WriteLine("Thank you for using Bank Management System!");
                            return;
                        default:
                            Console.WriteLine("Invalid choice! Try again.");
                            break;
                    }
                }
            }
        }
    }
}
