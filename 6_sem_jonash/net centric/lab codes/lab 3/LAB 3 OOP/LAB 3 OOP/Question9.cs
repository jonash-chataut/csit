using System;

class BankAccountQ9
{
    private double balance;

    public string AccountNumber { get; set; }
    public string AccountHolder { get; set; }

    public double Balance
    {
        get { return balance; }
        protected set { balance = value; }
    }

    public BankAccountQ9(string accountNumber, string accountHolder, double initialBalance)
    {
        AccountNumber = accountNumber;
        AccountHolder = accountHolder;
        Balance = initialBalance;
    }

    public virtual void Deposit(double amount)
    {
        if (amount > 0)
        {
            Balance += amount;
            Console.WriteLine("Deposited: " + amount);
        }
        else
        {
            Console.WriteLine("Invalid deposit amount.");
        }
    }

    public virtual void Withdraw(double amount)
    {
        if (amount > 0 && amount <= Balance)
        {
            Balance -= amount;
            Console.WriteLine("Withdrawn: " + amount);
        }
        else
        {
            Console.WriteLine("Insufficient balance or invalid amount.");
        }
    }

    public virtual void DisplayAccount()
    {
        Console.WriteLine("Account Number: " + AccountNumber);
        Console.WriteLine("Account Holder: " + AccountHolder);
        Console.WriteLine("Balance       : " + Balance);
    }
}

class SavingsAccountQ9 : BankAccountQ9
{
    private double interestRate = 5;

    public SavingsAccountQ9(string accountNumber, string accountHolder, double balance)
        : base(accountNumber, accountHolder, balance)
    {
    }

    public void AddInterest()
    {
        double interest = Balance * interestRate / 100;
        Balance += interest;
        Console.WriteLine("Interest Added: " + interest);
    }

    public override void Withdraw(double amount)
    {
        if (amount <= Balance)
        {
            Balance -= amount;
            Console.WriteLine("Savings Account Withdrawal: " + amount);
        }
        else
        {
            Console.WriteLine("Insufficient savings balance.");
        }
    }
}

class CurrentAccountQ9 : BankAccountQ9
{
    private double overdraftLimit = 5000;

    public CurrentAccountQ9(string accountNumber, string accountHolder, double balance)
        : base(accountNumber, accountHolder, balance)
    {
    }

    public override void Withdraw(double amount)
    {
        if (amount <= Balance + overdraftLimit)
        {
            Balance -= amount;
            Console.WriteLine("Current Account Withdrawal: " + amount);
        }
        else
        {
            Console.WriteLine("Overdraft limit exceeded.");
        }
    }
}

class Question9
{
    public static void Run()
    {
        BankAccountQ9 savings = new SavingsAccountQ9("SA001", "Ram", 20000);
        BankAccountQ9 current = new CurrentAccountQ9("CA001", "Shyam", 10000);

        Console.WriteLine("=== Savings Account ===");
        savings.Deposit(5000);
        savings.Withdraw(3000);

        SavingsAccountQ9 savingAccount = (SavingsAccountQ9)savings;
        savingAccount.AddInterest();

        savings.DisplayAccount();

        Console.WriteLine();

        Console.WriteLine("=== Current Account ===");
        current.Deposit(5000);
        current.Withdraw(12000);
        current.DisplayAccount();
    }
}
