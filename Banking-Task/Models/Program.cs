using ConsoleApp10.Models;

namespace ConsoleApp10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Account account1 = new Account("Ali", 1000);
            Account account2 = new Account("Veli", 2000);
            Account account3 = new Account("Fatima", 7000000);
            Account account4 = new Account("Sevil", 5000000);

            account1.Deposit(500);
            account1.Withdraw(200);
            account2.Deposit(500);
            account2.Withdraw(5000);

            account3.ShowInfo();

            Bank.ShowBankInfo();


        }
    }
}
