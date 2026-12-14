using System;
using System.Collections.Generic;

// Question 06: Even or Odd
// Task: Determine whether an entered number is even or odd.

Console.WriteLine("enter the number:");
int x = int.Parse(Console.ReadLine());
if (x%2 == 0)
{
    Console.WriteLine("it is even");
}
else
{
    Console.WriteLine("it is odd");
}
