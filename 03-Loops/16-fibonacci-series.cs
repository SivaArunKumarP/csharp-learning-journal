using System;
using System.Collections.Generic;

// Question 16: Fibonacci Series
// Task: Generate the first N Fibonacci numbers.

Console.WriteLine("Enter the number to print fibonacci series:");
int n = int.Parse(Console.ReadLine());
int l1 = 0;
int l2=1;
int sum=0;
for (int i=1;i<=n;i++)
{
   Console.Write($" {l1}");
   sum=l1+l2;
   l1=l2;
   l2=sum;
}
