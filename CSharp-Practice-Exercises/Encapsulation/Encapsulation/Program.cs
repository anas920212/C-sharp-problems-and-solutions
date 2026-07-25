using System;

class BankAccount
{
    private decimal balance;

    public void Deposit(decimal amount)
    {
        balance += amount;
    }

    public decimal GetBalance()
    {
        return balance;
    }
}

class Program
{
    static void Main()
    {
        BankAccount account = new BankAccount();

        // Deposit some money
        account.Deposit(1000);

        // Get and display the balance
        decimal currentBalance = account.GetBalance();
        Console.WriteLine($"Current balance: {currentBalance}");
    }
}
