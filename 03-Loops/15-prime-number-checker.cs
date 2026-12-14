using System;
using System.Collections.Generic;

// Question 15: Prime Number Checker
// Task: Determine whether a number is prime.

Console.WriteLine("Enter a number:");
int n = int.Parse(Console.ReadLine());

bool isPrime = true;

if (n <= 1)
{
    isPrime = false;
}
else
{
    for (int i = 2; i <= n / i; i++)
    {
        if (n % i == 0)
        {
            isPrime = false;
            break;
        }
    }
}

if (isPrime)
{
    Console.WriteLine($"{n} is prime");
}
else
{
    Console.WriteLine($"{n} is not prime");
}
