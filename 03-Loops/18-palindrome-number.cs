using System;
using System.Collections.Generic;

// Question 18: Palindrome Number
// Task: Check whether a number reads the same forward and backward.

Console.WriteLine("Enter the number to checked:");
int n = int.Parse(Console.ReadLine());
int og=n;
int reversed=0;
while (n != 0)
{
   int ld=n%10;
   reversed=(reversed*10)+ld;
   n=n/10;
}
if (og == reversed)
{
   Console.WriteLine("it is palindrome");
}
else
{
      Console.WriteLine("it is NOT palindrome");
}
