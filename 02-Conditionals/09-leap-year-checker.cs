using System;
using System.Collections.Generic;

// Question 09: Leap Year Checker
// Task: Determine whether a given year is a leap year.

Console.WriteLine("enter the year:");
int x = int.Parse(Console.ReadLine());
if ((x%4==0 && x%100 !=0) || (x%400==0) )
{
    Console.WriteLine($"leap year");
}
else
{
    Console.WriteLine($"not a leap year");
}
