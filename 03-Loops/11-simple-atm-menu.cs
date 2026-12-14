using System;
using System.Collections.Generic;

// Question 11: Simple ATM Menu
// Task: Use a switch statement to implement balance inquiry, deposit and withdrawal options.


double balance = 10000;
bool running = true;

while (running)
{
    Console.WriteLine("\nWelcome to ATM");
    Console.WriteLine("1. Check Balance");
    Console.WriteLine("2. Deposit");
    Console.WriteLine("3. Withdraw");
    Console.WriteLine("Any other number to Exit");

    int choice = int.Parse(Console.ReadLine());

    switch (choice)
    {
        case 1:
            Console.WriteLine($"Current balance: Rs.{balance}");
            break;

        case 2:
            Console.WriteLine("Enter deposit amount:");
            double deposit = double.Parse(Console.ReadLine());

            if (deposit > 0)
            {
                balance += deposit;
                Console.WriteLine("Deposit successful");
            }
            else
            {
                Console.WriteLine("Invalid amount");
            }
            break;

        case 3:
            Console.WriteLine("Enter withdrawal amount:");
            double withdraw = double.Parse(Console.ReadLine());

            if (withdraw <= 0)
            {
                Console.WriteLine("Invalid amount");
            }
            else if (withdraw > balance)
            {
                Console.WriteLine("Insufficient balance");
            }
            else
            {
                balance -= withdraw;
                Console.WriteLine("Withdrawal successful");
            }
            break;

        default:
            Console.WriteLine("Thank you for using our ATM");
            running = false;
            break;
    }
}