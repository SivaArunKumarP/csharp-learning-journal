using System;
using System.Collections.Generic;

// Question 13: Sum of Natural Numbers
// Task: Calculate the sum of numbers from 1 to N.

Console.WriteLine("Enter the number to find sum of n natural numbers:");
int n = int.Parse(Console.ReadLine());
int sum = 0;
for (int i=1;i<=n;i++)
{
   sum =sum +i;
}
Console.WriteLine($"sum of {n} natural numbers is "+ sum);
