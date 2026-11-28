using System;

class BankAccount
{
   
    public string AccountNumber { get; set; }

    private double balance;

    public double Balance
    {
        get { return balance; }
        set
        {
            if (value >= 0)
            {
                balance = value;
            }
            else
            {
                Console.WriteLine("Balance cannot be negative.");
            }
        }
    }

    
    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            Balance += amount;
        }
        else
        {
            Console.WriteLine("Deposit amount must be greater than 0.");
        }
    }
}

class A2P1
{
    static void Main()
    {
        BankAccount account = new BankAccount();

        account.AccountNumber = "ACC1001";
        account.Balance = 5000;

        account.Deposit(2000);

        Console.WriteLine("Account Number: " + account.AccountNumber);
        Console.WriteLine("Final Balance: " + account.Balance);
    }
}