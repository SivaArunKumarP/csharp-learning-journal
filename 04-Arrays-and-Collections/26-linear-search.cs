using System;
using System.Collections.Generic;

// Question 26: Linear Search
// Task: Search for a given element and return its index.

List<int> l = [1,2,3,4,5,6,7,8,9,10];
int n = l.Count;
Console.WriteLine("Enter number to be found in list:");
int x= int.Parse(Console.ReadLine());
bool signal=false;
for (int i = 0; i < n; i++)
{
   if (l[i] == x)
   {
      Console.WriteLine("element found at index :"+i);
      signal=true;
   }
}
if (signal == false)
{
   Console.WriteLine("element not in list");
}
