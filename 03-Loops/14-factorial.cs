using System;
using System.Collections.Generic;

// Question 14: Factorial
// Task: Calculate the factorial of a given number.
// Original practice solution transcribed from Code Practice.docx.

Console.WriteLine("Enter a number:");
int n = int.Parse(Console.ReadLine());

if (n < 0)
{
    Console.WriteLine("Factorial is not defined for negative numbers.");
}
else
{
    long fact = 1;

    for (int i = n; i >= 1; i--)
    {
        fact *= i;
    }

    Console.WriteLine($"Factorial of {n} is {fact}");
}
