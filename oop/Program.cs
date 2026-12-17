using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Net;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;


//Classes, Constructors, and Properties

namespace oop
{
    internal class Program
    {
        public class BankAccount
        {
            private decimal _balance;
            public string AccountNumber { get; }
            public string OwnerName { get; set; }

            public string Currency { get; set; } = "USD";
            public decimal Balance
            {
                get => _balance;
                private set
                {
                    if (value < 0)
                    {
                        throw new ArgumentOutOfRangeException(nameof(value), "Balance cannot be negative.");
                    }
                    _balance = value;

                }
            }

            public BankAccount(string accountNumber, string ownerName, decimal initialDeposit = 500m)
            {
                if (string.IsNullOrWhiteSpace(accountNumber))
                    throw new ArgumentException("Account number is required.", nameof(accountNumber));

                AccountNumber = accountNumber;
                OwnerName = ownerName;
                Balance = initialDeposit;
            }
            public void Deposit(decimal amount)
            {
                if (amount <= 0)
                    throw new ArgumentOutOfRangeException(nameof(amount), "Deposit must be positive.");

                Balance += amount;
            }

            public virtual bool Withdraw(decimal amount)
            {
                if (amount <= 0 || amount > Balance)
                    return false;
                Balance -= amount;
                return true;
               
            }

        }

        
        static void Main(string[] args)
        {
            //object
            BankAccount acc = new BankAccount("23344254", "Tityamony", 500m);
            Console.WriteLine($"Account: {acc.AccountNumber} | Owner: {acc.OwnerName} | Balance: {acc.Balance} {acc.Currency}");

            bool withdrawn = acc.Withdraw(100m);
            Console.WriteLine($"Withdraw 100 success: {withdrawn} | Balance: {acc.Balance} {acc.Currency}");

            bool overdrawn = acc.Withdraw(1000m);
            Console.WriteLine($"Withdraw 1000 success: {overdrawn} | Balance: {acc.Balance} {acc.Currency}");
        

    }
    }
}
