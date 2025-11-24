namespace Task_1;

public class BankAccount
{
    private string accountNumber;
    private double balance;

    // Read-only property
    public string AccountNumber
    {
        get { return accountNumber; }
    }

    // Balance cannot be 0 or negative, private set
    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value <= 0)
            {
                throw new Exception("Balance must be greater than 0");
            }
            balance = value;
        }
    }

    // Constructor
    public BankAccount(string accountNumber, double balance)
    {
        this.accountNumber = accountNumber;
        Balance = balance;   // uses the property validation
    }

    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            throw new Exception("Deposit amount must be positive");
        }

        balance += amount;
        Console.WriteLine($"Deposited: {amount}");
    }

    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            throw new Exception("Withdraw amount must be positive");
        }
        if (amount > balance)
        {
            throw new Exception("Insufficient balance");
        }

        balance -= amount;
        Console.WriteLine($"Withdrawn: {amount}");
    }
}
