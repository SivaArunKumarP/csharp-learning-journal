using System;
using System.Collections.Generic;

// Question 08: Grade Calculator
// Task: Accept marks and assign grades based on predefined ranges.

Console.WriteLine("Enter the mark:");
int x = int.Parse(Console.ReadLine());

if (x < 0 || x > 100)
{
    Console.WriteLine("Invalid marks");
}
else if (x > 90)
{
    Console.WriteLine("O Grade");
}
else if (x > 70)
{
    Console.WriteLine("B Grade");
}
else
{
    Console.WriteLine("Fail");
}
