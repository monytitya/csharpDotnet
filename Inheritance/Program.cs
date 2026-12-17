using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{

    // Inheritance  & Polymorphism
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

        //Inheritance: Derived class from BankAccount
        public sealed class SavingsAccount : BankAccount
        {
            public decimal InterestRate { get; }
            public decimal MinimumBalance { get; }

            public SavingsAccount(
                string accountNumber, 
                string ownerName, 
                decimal initialDeposit = 500,
                decimal minimumBalance = 0) : 
                base(accountNumber, ownerName, initialDeposit)
            {
                if (minimumBalance < 0)
                    throw new ArgumentOutOfRangeException(nameof(minimumBalance), "Minimum balance cannot be negative.");

                if (initialDeposit < minimumBalance)
                    throw new ArgumentException("Initial deposit must be at least the minimum balance.", nameof(initialDeposit));

                MinimumBalance = minimumBalance;
            }

            public override bool Withdraw(decimal amount)
            {
                if (amount <= 0 || Balance - amount < MinimumBalance)
                    return false;
                return base.Withdraw(amount);

            }
            public void ApplyMonthlyInterest()
            {
                decimal interest = Balance * (InterestRate / 12m);
                if (interest > 0)
                {
                    Deposit(interest);
                }
            }
        };



    


        //The main of classes
        static void Main(string[] args)
        {
            BankAccount checking = new BankAccount("ACC-1001", "Dara Sok", 250m);
            Console.WriteLine($"Checking | {checking.AccountNumber} | Balance: {checking.Balance} {checking.Currency}");
            Console.WriteLine($"Withdraw 250: {checking.Withdraw(250m)} | Balance: {checking.Balance} {checking.Currency}");

            Console.WriteLine();

            SavingsAccount savings = new SavingsAccount("SAV-2001", "Dara Sok", 300m, minimumBalance: 50m);
            Console.WriteLine($"Savings  | {savings.AccountNumber} | Min Balance: {savings.MinimumBalance} | Balance: {savings.Balance} {savings.Currency}");

            Console.WriteLine($"Withdraw 200: {savings.Withdraw(200m)} | Balance: {savings.Balance} {savings.Currency}");

            Console.WriteLine($"Withdraw 60:  {savings.Withdraw(60m)} | Balance: {savings.Balance} {savings.Currency}");

            savings.Deposit(50m);
            Console.WriteLine($"Deposit 50:   Balance: {savings.Balance} {savings.Currency}");
            Console.WriteLine($"Withdraw 100: {savings.Withdraw(100m)} | Balance: {savings.Balance} {savings.Currency}");
        }
    }
}
