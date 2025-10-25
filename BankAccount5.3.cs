using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5._3
{
    public class BankAccount5 : Interface5
    {
        private static Random rand = new Random();
        private int account_number;
        private string? name;
        private decimal balance;

        public BankAccount5()
        {
            this.Name = "Nothing";
            this.Account_number = 0;
            this.Balance = 0;
        }
        public BankAccount5(int account_number, string? name, decimal balance)
        {
            this.account_number = account_number;
            this.name = name;
            this.balance = balance;
        }

        public int Account_number { get; private set; }

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentNullException("Value cannot be null or whitespace.", nameof(value));
                }

                name = value;
            }
        }

        public decimal Balance
        {
            get { return balance; }
            set
            {
                if(value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Balance cannot be negative.");
                } 

                balance = value;
            }
        }
 
        public void New_account()
        {
            Console.Write($"Enter your name with a capital letter: ");
            this.Name = Console.ReadLine() ?? "Nothing";
            Console.WriteLine();

            Console.Write($"Your bank account number: ");
            int number = rand.Next(1000, 10000);
            this.Account_number = number;
            Console.Write($"{number}");
            Console.WriteLine();

            Console.Write($"Enter how much money you have in your account: ");
            decimal balancenumber;
            while (!decimal.TryParse(Console.ReadLine(), out balancenumber) || balancenumber < 0)
            {
                Console.WriteLine("Wrong format or negative value. Please try again.");
                Console.Write($"Enter a positive amount (e.g., 50 or 0): ");
            }
            this.Balance = balancenumber;
            Console.WriteLine();
        }

        public void ShowInfo()
        {
            Console.WriteLine("-----------------------------------");
            Console.WriteLine($"Owner: {this.Name}");
            Console.WriteLine($"Account Number: {this.Account_number}");
            Console.WriteLine($"Balance: {this.Balance} UAH");
            Console.WriteLine("-----------------------------------");
        }
        public void Delete_account()
        {
            if (this.Balance > 0)
            {
                Console.WriteLine($"ERROR: Cannot delete account {this.Account_number}.");
                Console.WriteLine($"You still have {this.Balance} money. Please withdraw funds first.");
            }
            else 
            {
     
                Console.WriteLine($"SUCCESS: Account {this.Account_number} for {this.Name} is being deleted.");

                this.Name = "DELETED";
                this.Account_number = 0;
                this.Balance = 0;
            }
        }
    }

    public class CurrentAccount : BankAccount5
    {
        public CurrentAccount() : base()
        {
        }
        public CurrentAccount(int account_number, string? name, decimal balance) : base(account_number, name, balance)
        {
        }

        public void Withdraw(decimal amount)
        {
            if (this.Balance >= amount)
            {
                this.Balance -= amount;
                Console.WriteLine($"Withdrawn from the card {amount}. New balance: {this.Balance}");
                if (this.Balance == 0)
                {
                    Console.WriteLine("Balance 0. The account deletion process is initiated.");
                    this.Delete_account();
                }
            }
            else
            {
                Console.WriteLine("Insufficient funds.");
            }
        }

        public void Deposit(decimal amount)
        {
            this.Balance += amount;
            Console.WriteLine($"Deposit of {amount}. New balance: {this.Balance}");
        }

    }

    public class DepositAccount : BankAccount5
    {
        public DepositAccount() : base()
        {
        }
        public DepositAccount(int account_number, string? name, decimal balance) : base(account_number, name, balance)
        {
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine($"The top - up amount must be positive.");
                return;
            }

            this.Balance += amount;
            Console.WriteLine($"Deposit account {this.Account_number} has been credited with {amount}. New balance: {this.Balance}");
        }

        public void Withdraw(decimal amount)
        {
            decimal penalty = amount * 0.10m;
            decimal totalWithPenalty = amount + penalty;

            if (this.Balance >= totalWithPenalty)
            {
                this.Balance -= totalWithPenalty;
                Console.WriteLine($"{amount} deducted with a penalty of {penalty}.");
                Console.WriteLine($"New balance: {this.Balance}");

                if (this.Balance == 0)
                {
                    this.Delete_account();
                }
            }
            else
            {
                Console.WriteLine($"Insufficient funds ({totalWithPenalty} required with penalty).");
            }
        }
    }
}
