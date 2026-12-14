using System;
using System.Collections.Generic;

// Question 37: BankAccount Class
// Task: Create a BankAccount class containing account holder name, account number and balance. Create two bank account objects and display their individual account details. Verify that modifying one account's balance does not affect the other.

BankAccount c1 = new BankAccount();

c1.Account_No = 101;
c1.Balance = 27000;
c1.Name = "Siva";

BankAccount c2 = new BankAccount();

c2.Account_No = 103;
c2.Balance = 99000;
c2.Name = "Arun";

c1.DisplayDetails();
c2.DisplayDetails();

c1.UpdateBalance(33000);

c1.DisplayDetails();
c2.DisplayDetails();

class BankAccount
{
    public string Name = "";
    public long Account_No;
    public int Balance;

    public void DisplayDetails()
    {
        Console.WriteLine(
            $"Name: {Name} | Account Number: {Account_No} | Balance: {Balance}"
        );
    }

    public void UpdateBalance(int amount)
    {
        Balance += amount;

        Console.WriteLine(
            $"Balance updated. Current balance: {Balance}"
        );
    }
}
