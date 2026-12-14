using System;
using System.Collections.Generic;

// Question 02: Simple Calculator
// Task: Accept two numbers and perform addition, subtraction, multiplication and division.


Console.WriteLine("enter number a:");
int a = int.Parse(Console.ReadLine());
Console.WriteLine("enter number b:");
int b = int.Parse(Console.ReadLine());

Console.WriteLine($"The Sum of {a} and {b} is :" + (a+b));
Console.WriteLine($"The Difference of {a} and {b} is :" + (a-b));
Console.WriteLine($"The product of {a} and {b} is :" + (a*b));
if (b != 0)
{
    Console.WriteLine($"Quotient: {(double)a / b}");
}
else
{
    Console.WriteLine("Division by zero is not allowed.");
}
