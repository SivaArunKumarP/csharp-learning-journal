using System;
using System.Collections.Generic;

// Question 27: String Palindrome
// Task: Check whether a string is a palindrome, ignoring case.

Console.WriteLine("Enter the string to check palindrome");
string x= Console.ReadLine();
int n =x.Length;
string reversed="";
for (int i = n - 1; i >= 0; i--)
{
   reversed+=x[i];
}
if (x.ToLower() == reversed.ToLower())
{
   Console.WriteLine("it is pallindrome");
}
else
{
   Console.WriteLine("it is not palindrome");
}
