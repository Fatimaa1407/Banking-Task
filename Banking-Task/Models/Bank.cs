using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp10.Models
{
    static class Bank
    {
   public const string BankName = "CodeBank";
   public static int TotalAccounts;
        public static readonly DateTime CreatedDate;


         static Bank()
        {
            CreatedDate = DateTime.Now;
            TotalAccounts++;
             
        }

        public static void ShowBankInfo()
        {
            Console.WriteLine($"Bank Name: {BankName}, Total Accounts: {TotalAccounts}, Created Date: {CreatedDate}");
        }
    }
}
