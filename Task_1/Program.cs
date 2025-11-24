using System;
using Task_1;

class Program
{
    static void Main(string[] args)
    {
        BankAccount account = new BankAccount("AC12345", 5000);

        Console.WriteLine("Account Number: " + account.AccountNumber);
        Console.WriteLine("Initial Balance: " + account.Balance);

        account.Deposit(2000);
        account.Withdraw(1500);

        Console.WriteLine("Remaining Balance: " + account.Balance);
    }
}