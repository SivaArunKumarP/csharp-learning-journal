using System;
using System.Collections.Generic;

// Question 28: Character Frequency
// Task: Count the frequency of each character in a string.

Console.WriteLine("Enter the string :");
string x= Console.ReadLine();
Dictionary<char, int> count = [];
int n= x.Length;
for (int i=0; i< n;i++)
{
   if (count.ContainsKey(x[i]))
   {
      count[x[i]]+=1;
   }
   else
   {
      count[x[i]]=1;
   }
}
foreach(var item in count)
{
   Console.WriteLine($"{item.Key} : {item.Value}");
}
