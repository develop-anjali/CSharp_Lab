using System;

class BankAccount
{
    public string AccountNumber { get; set; }
    public string AccountHolder { get; set; }
    private double balance;

    public double Balance
    {
        get
        {
            return balance;
        }
    }

    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            balance = balance + amount;
            Console.WriteLine("Amount deposited successfully.");
        }
        else
        {
            Console.WriteLine("Invalid deposit amount.");
        }
    }

    
    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Invalid withdrawal amount.");
        }
        else if (amount > balance)
        {
            Console.WriteLine("Insufficient balance.");
        }
        else
        {
            balance = balance - amount;
            Console.WriteLine("Amount withdrawn successfully.");
        }
    }
}

class A2P6
{
    static void Main()
    {
        BankAccount account = new BankAccount();

        account.AccountNumber = "ACC101";
        account.AccountHolder = "Harsh";

        account.Deposit(10000);
        account.Withdraw(3000);

        Console.WriteLine("\nAccount Number: " + account.AccountNumber);
        Console.WriteLine("Account Holder: " + account.AccountHolder);
        Console.WriteLine("Updated Balance: ₹" + account.Balance);
    }
}