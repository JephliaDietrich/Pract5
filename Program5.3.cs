namespace Task5._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CurrentAccount current = new CurrentAccount();

            current.New_account();

            current.ShowInfo();

            Console.WriteLine("\n>>> Testing CurrentAccount...");
            current.Deposit(500m);
            current.Withdraw(200m); 
            current.ShowInfo(); 

            Console.WriteLine("\n\n>>> Creating a Deposit Account (DepositAccount)...");

            DepositAccount deposit = new DepositAccount();

            deposit.New_account();
            deposit.ShowInfo();

            Console.WriteLine("\n>>> Testing DepositAccount...");
            deposit.Deposit(1000m);

            deposit.Withdraw(500m);
            deposit.ShowInfo();

            Console.WriteLine("\n\n>>> Testing Delete_account...");
            current.Withdraw(current.Balance); 


            current.ShowInfo(); 
        }
    }
}
