using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp10.Models
{
    internal class Account
    {
        private string _ownerName;
        public string OwnerName
        {
            get { return _ownerName; }
            set { _ownerName = value; }
        }
        private double _balance;
        public double Balance
        { get { return _balance; }
            set { 
                if (value >= 0)
                    _balance = value;
            else
                    Console.WriteLine("Balance cannot negative");
            } 
        }
        public readonly string AccountNumber;
        public static int AccountCounter;


        public Account(string ownerName, double Balance)
        {
            OwnerName = ownerName;
            Balance = Balance;
            AccountNumber = Guid.NewGuid().ToString();
            AccountCounter++;
            Bank.TotalAccounts++;
        }

        public void Deposit(double amount)
        {
            if (amount > 0)
                Balance += amount;
            else
                Console.WriteLine("Deposit amount must be positive");
        }

        public void Withdraw(double amount)
        {
            if (amount > 0 && amount <= Balance)
                Balance -= amount;
            else
                Console.WriteLine("Invalid withdrawal amount");
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Owner name: {OwnerName}, Balance: {Balance}, Account number: {AccountNumber}");

        }



    }
}
