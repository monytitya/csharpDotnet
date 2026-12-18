using System;
using System.Collections.Generic;

namespace Inheritance
{
    internal class Program
    {
        public abstract class BankAccount
        {
            private decimal _balance;
            public string AccountNumber { get; }
            public string OwnerName { get; set; }
            public string Currency { get; set; } = "USD";
            public decimal Balance
            {
                get => _balance;
                protected set
                {
                    if (value < 0 && !AllowsNegativeBalance)
                        throw new ArgumentOutOfRangeException(nameof(value), "Balance cannot be negative.");

                    _balance = value;
                }
            }

            protected virtual bool AllowsNegativeBalance => false;

            protected BankAccount(string accountNumber, string ownerName, decimal initialDeposit = 500m)
            {
                if (string.IsNullOrWhiteSpace(accountNumber))
                    throw new ArgumentException("Account number is required.", nameof(accountNumber));

                AccountNumber = accountNumber;
                OwnerName = ownerName;
                Balance = initialDeposit;
            }

            public virtual void Deposit(decimal amount)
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

            public abstract void PerformMonthlyMaintenance();
        }

        public sealed class SavingsAccount : BankAccount
        {
            public decimal InterestRate { get; }
            public decimal MinimumBalance { get; }

            public SavingsAccount(
                string accountNumber,
                string ownerName,
                decimal initialDeposit = 500m,
                decimal minimumBalance = 0m,
                decimal interestRate = 0.02m)
                : base(accountNumber, ownerName, initialDeposit)
            {
                if (minimumBalance < 0)
                    throw new ArgumentOutOfRangeException(nameof(minimumBalance), "Minimum balance cannot be negative.");
                if (interestRate < 0)
                    throw new ArgumentOutOfRangeException(nameof(interestRate), "Interest rate cannot be negative.");
                if (initialDeposit < minimumBalance)
                    throw new ArgumentException("Initial deposit must be at least the minimum balance.", nameof(initialDeposit));

                MinimumBalance = minimumBalance;
                InterestRate = interestRate;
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
                    Deposit(interest);
            }

            public override void PerformMonthlyMaintenance() => ApplyMonthlyInterest();
        }

        public sealed class CheckingAccount : BankAccount
        {
            public decimal OverdraftLimit { get; }

            protected override bool AllowsNegativeBalance => true;

            public CheckingAccount(
                string accountNumber,
                string ownerName,
                decimal initialDeposit = 0m,
                decimal overdraftLimit = 200m)
                : base(accountNumber, ownerName, initialDeposit)
            {
                if (overdraftLimit < 0)
                    throw new ArgumentOutOfRangeException(nameof(overdraftLimit), "Overdraft limit cannot be negative.");

                OverdraftLimit = overdraftLimit;
            }

            public override bool Withdraw(decimal amount)
            {
                if (amount <= 0 || Balance - amount < -OverdraftLimit)
                    return false;

                Balance -= amount;
                return true;
            }

            public override void PerformMonthlyMaintenance()
            {
                if (Balance < 0)
                    Balance -= 15m;
            }
        }

        static void Main(string[] args)
        {
            var checking = new CheckingAccount("ACC-1001", "Dara Sok", 250m, overdraftLimit: 200m);
            var savings = new SavingsAccount("SAV-2001", "Dara Sok", 300m, minimumBalance: 50m, interestRate: 0.06m);

            List<BankAccount> accounts = [checking, savings];

            Console.WriteLine($"Withdraw 400 from checking: {checking.Withdraw(400m)} | Balance: {checking.Balance}");
            Console.WriteLine($"Withdraw 200 from savings:  {savings.Withdraw(200m)} | Balance: {savings.Balance}");
            Console.WriteLine($"Withdraw 60 from savings:   {savings.Withdraw(60m)} | Balance: {savings.Balance}");

            savings.Deposit(50m);
            Console.WriteLine($"Deposit 50 to savings:      Balance: {savings.Balance}");

            Console.WriteLine("\n--- Monthly Maintenance (Polymorphism) ---");
            foreach (BankAccount account in accounts)
            {
                account.PerformMonthlyMaintenance();
                Console.WriteLine($"{account.AccountNumber} ({account.GetType().Name}): {account.Balance:F2} {account.Currency}");
            }
        }
    }
}