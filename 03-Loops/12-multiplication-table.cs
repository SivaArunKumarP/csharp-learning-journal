using System;
using System.Collections.Generic;

// Question 12: Multiplication Table
// Task: Print the multiplication table of a given number up to 10.

Console.WriteLine("Enter the number for which you need multiplication table:");
int x = int.Parse(Console.ReadLine());
for (int i=1;i<=10;i++)
{
   Console.WriteLine($"{x} times {i} is "+(x*i));
}
