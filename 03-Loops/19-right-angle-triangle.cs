using System;
using System.Collections.Generic;

// Question 19: Right Angle Triangle
// Task: Print a right-angle triangle pattern.

Console.WriteLine("Enter the height of right triangle:");
int n = int.Parse(Console.ReadLine());
for (int i = 1; i <= n; i++)
{
   Console.WriteLine(new string('*',i));
}
