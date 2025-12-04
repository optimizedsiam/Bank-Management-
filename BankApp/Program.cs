// Simple Console Banking Application
// Features:
// - Create account
// - Deposit and withdraw
// - Check balance
// - Display account detail
// Build: `dotnet run` inside the project folder

using System;
using System.Collections.Generic;

class BankAccount
{
    public int AccountNumber { get; }
    public string Owner { get; }
    public decimal Balance { get; private set; }

    public BankAccount(int accountNumber, string owner)
    {
        AccountNumber = accountNumber;
        Owner = owner;
        Balance = 0m;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Deposit amount must be positive.");
        Balance += amount;
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Withdrawal amount must be positive.");
        if (amount > Balance) return false;
        Balance -= amount;
        return true;
    }

    public override string ToString()
    {
        return $"Account #{AccountNumber} - {Owner} - Balance: {Balance:C}";
    }
}

class Program
{
    static List<BankAccount> accounts = new List<BankAccount>();
    static int nextAccountNumber = 1001;

    static void Main()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Simple Banking System");
            Console.WriteLine("1. Create account");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. Check balance");
            Console.WriteLine("5. Display account detail");
            Console.WriteLine("6. List all accounts");
            Console.WriteLine("0. Exit");
            Console.Write("Select option: ");

            var input = Console.ReadLine();
            Console.WriteLine();

            switch (input)
            {
                case "1": CreateAccount(); break;
                case "2": Deposit(); break;
                case "3": Withdraw(); break;
                case "4": CheckBalance(); break;
                case "5": DisplayAccount(); break;
                case "6": ListAllAccounts(); break;
                case "0": return;
                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }
        }
    }

    static void CreateAccount()
    {
        Console.Write("Owner name: ");
        var owner = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(owner))
        {
            Console.WriteLine("Owner name is required.");
            return;
        }

        var acc = new BankAccount(nextAccountNumber++, owner);
        accounts.Add(acc);
        Console.WriteLine($"Created {acc}");
    }

    static BankAccount FindAccountByNumber()
    {
        Console.Write("Account number: ");
        var s = Console.ReadLine();
        if (!int.TryParse(s, out var number))
        {
            Console.WriteLine("Invalid account number.");
            return null;
        }

        var acc = accounts.Find(a => a.AccountNumber == number);
        if (acc == null) Console.WriteLine("Account not found.");
        return acc;
    }

    static void Deposit()
    {
        var acc = FindAccountByNumber();
        if (acc == null) return;

        Console.Write("Amount to deposit: ");
        if (!decimal.TryParse(Console.ReadLine(), out var amount))
        {
            Console.WriteLine("Invalid amount.");
            return;
        }

        try
        {
            acc.Deposit(amount);
            Console.WriteLine($"Deposit successful. New balance: {acc.Balance:C}");
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
        }
    }

    static void Withdraw()
    {
        var acc = FindAccountByNumber();
        if (acc == null) return;

        Console.Write("Amount to withdraw: ");
        if (!decimal.TryParse(Console.ReadLine(), out var amount))
        {
            Console.WriteLine("Invalid amount.");
            return;
        }

        try
        {
            var ok = acc.Withdraw(amount);
            if (ok) Console.WriteLine($"Withdrawal successful. New balance: {acc.Balance:C}");
            else Console.WriteLine("Insufficient funds.");
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
        }
    }

    static void CheckBalance()
    {
        var acc = FindAccountByNumber();
        if (acc == null) return;
        Console.WriteLine($"Balance for account #{acc.AccountNumber}: {acc.Balance:C}");
    }

    static void DisplayAccount()
    {
        var acc = FindAccountByNumber();
        if (acc == null) return;
        Console.WriteLine(acc.ToString());
    }

    static void ListAllAccounts()
    {
        if (accounts.Count == 0)
        {
            Console.WriteLine("No accounts available.");
            return;
        }

        foreach (var a in accounts)
        {
            Console.WriteLine(a.ToString());
        }
    }
}
