using System;
using System.Collections.Generic;
using System.Data.Common;

namespace Inheritance.NextStep
{
    public enum TransactionType
    {
        Deposit,
        Withdrawal,
        Interest,
        Fee,
        TransferIn,
        TransferOut
    }
    public sealed record Transaction(
        DateTime TimestampUtc,
        TransactionType Type,
        decimal Amount,
        decimal BalanceAfter,
        string Note);

    public interface IInterestBearing
    {
        decimal InterestRate { get; }
        void ApplyMonthlyInterest();
    }

    public interface ITransferable
    {
        bool TryTransferTo(BankAccount destination, decimal amount, out string error);
    }

    public interface IOverdraftFeePolicy
    {
        decimal CalculateFee(decimal currentBalance, decimal overdraftLimit);
    }

    public sealed class FlatOverdraftFeePolicy : IOverdraftFeePolicy
    {
        private readonly decimal _fee;
        public FlatOverdraftFeePolicy(decimal fee = 15m)
        {
            if (fee < 0)
                throw new ArgumentOutOfRangeException(nameof(fee), "Fee cannot be negative.");
            _fee = fee;
        }

        public decimal CalculateFee(decimal currentBalance, decimal overdraftLimit) =>
            currentBalance < 0 ? _fee : 0m;
    }

    public abstract class BankAccount
    {
        private readonly List<Transaction> _transactions = [];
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

        public IReadOnlyList<Transaction> Transactions => _transactions.AsReadOnly();

        protected virtual bool AllowsNegativeBalance => false;

        protected BankAccount(string accountNumber, string ownerName, decimal initialDeposit = 500m)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                throw new ArgumentException("Account number is required.", nameof(accountNumber));

            AccountNumber = accountNumber;
            OwnerName = ownerName;
            Balance = initialDeposit;

            if (initialDeposit > 0)
                RecordTransaction(TransactionType.Deposit, initialDeposit, "Opening balance");
        }

        protected void RecordTransaction(TransactionType type, decimal amount, string note) =>
            _transactions.Add(new Transaction(DateTime.UtcNow, type, amount, Balance, note));

        public virtual void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Deposit must be positive.");

            Balance += amount;
            RecordTransaction(TransactionType.Deposit, amount, "Deposit");
        }

        public virtual bool Withdraw(decimal amount)
        {
            if (amount <= 0 || amount > Balance)
                return false;

            Balance -= amount;
            RecordTransaction(TransactionType.Withdrawal, amount, "Withdrawal");
            return true;
        }

        public abstract void PerformMonthlyMaintenance();
    }

    public sealed class SavingsAccount : BankAccount, IInterestBearing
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
            decimal interest = Math.Round(Balance * (InterestRate / 12m), 2, MidpointRounding.AwayFromZero);
            if (interest <= 0)
                return;

            Balance += interest;
            RecordTransaction(TransactionType.Interest, interest, $"Monthly interest ({InterestRate:P1})");
        }

        public override void PerformMonthlyMaintenance() => ApplyMonthlyInterest();
    }

    public sealed class CheckingAccount : BankAccount, ITransferable
    {
        private readonly IOverdraftFeePolicy _feePolicy;

        public decimal OverdraftLimit { get; }
        protected override bool AllowsNegativeBalance => true;

        public CheckingAccount(
            string accountNumber,
            string ownerName,
            decimal initialDeposit = 0m,
            decimal overdraftLimit = 200m,
            IOverdraftFeePolicy? feePolicy = null)
            : base(accountNumber, ownerName, initialDeposit)
        {
            if (overdraftLimit < 0)
                throw new ArgumentOutOfRangeException(nameof(overdraftLimit), "Overdraft limit cannot be negative.");

            OverdraftLimit = overdraftLimit;
            _feePolicy = feePolicy ?? new FlatOverdraftFeePolicy(15m);
        }

        public override bool Withdraw(decimal amount)
        {
            if (amount <= 0 || Balance - amount < -OverdraftLimit)
                return false;

            Balance -= amount;
            RecordTransaction(TransactionType.Withdrawal, amount, "Withdrawal");
            return true;
        }

        public bool TryTransferTo(BankAccount destination, decimal amount, out string error)
        {
            error = string.Empty;

            if (destination is null)
            {
                error = "Destination account is required.";
                return false;
            }
            if (ReferenceEquals(this, destination))
            {
                error = "Cannot transfer to the same account.";
                return false;
            }
            if (Currency != destination.Currency)
            {
                error = $"Currency mismatch ({Currency} vs {destination.Currency}).";
                return false;
            }
            if (!Withdraw(amount))
            {
                error = "Insufficient funds or invalid transfer amount.";
                return false;
            }

            destination.Deposit(amount);
            return true;
        }

        public override void PerformMonthlyMaintenance()
        {
            decimal fee = _feePolicy.CalculateFee(Balance, OverdraftLimit);
            if (fee <= 0)
                return;

            Balance -= fee;
            RecordTransaction(TransactionType.Fee, fee, "Overdraft maintenance fee");
        }
    }

    internal class Program
    {
        static void Main()
        {
            var checking = new CheckingAccount("ACC-1001", "Dara Sok", 250m, 200m, new FlatOverdraftFeePolicy(15m));
            var savings = new SavingsAccount("SAV-2001", "Dara Sok", 300m, 50m, 0.06m);

            List<BankAccount> accounts = [checking, savings];

            if (checking.TryTransferTo(savings, 100m, out string error))
                Console.WriteLine($"Transferred 100 to {savings.AccountNumber}.");
            else
                Console.WriteLine($"Transfer failed: {error}");

            Console.WriteLine("\n--- Interest-Bearing Accounts Only ---");
            foreach (var account in accounts)
            {
                if (account is IInterestBearing interestAccount)
                {
                    interestAccount.ApplyMonthlyInterest();
                    Console.WriteLine($"{account.AccountNumber} new balance: {account.Balance:F2}");
                }
            }

            Console.WriteLine("\n--- Statement for Savings ---");
            foreach (var tx in savings.Transactions)
                Console.WriteLine($"{tx.Type,-12} {tx.Amount,8:F2} -> {tx.BalanceAfter,8:F2} ({tx.Note})");
        }
    }
}