using System;
using System.Collections.Generic;

// Question 17: Reverse a Number
// Task: Reverse an integer without converting it into a string.

Console.WriteLine("Enter the number to be reversed:");
int n = int.Parse(Console.ReadLine());
int og=n;
int reversed=0;
while (n != 0)
{
   int ld=n%10;
   reversed=(reversed*10)+ld;
   n=n/10;
}
Console.WriteLine($"reverse of {og} is "+ reversed);
