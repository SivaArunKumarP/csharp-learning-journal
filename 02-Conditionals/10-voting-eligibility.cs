using System;
using System.Collections.Generic;

// Question 10: Voting Eligibility
// Task: Check eligibility using age and citizenship status.

Console.WriteLine("enter the age:");
int x = int.Parse(Console.ReadLine());
Console.WriteLine("enter your citizenship:");
string y= Console.ReadLine();
if (x>18 && y.Equals("Indian", StringComparison.OrdinalIgnoreCase))
{
    Console.WriteLine($"Eligible for voting");
}
else
{
    Console.WriteLine($"not eligible for voting! get out");
}
