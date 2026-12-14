using System;
using System.Collections.Generic;

// Question 22: Array Statistics
// Task: Find the sum, average, minimum and maximum of an integer array.

List<int> l = [1,2,3,4,5,6];
int n = l.Count;
float sum=0;
int min=9999;
int max=0;
foreach (int i in l)
{
   sum += i;
   if (i < min)
   {
      min=i;
   }
   if (i > max)
   {
      max=i;
   }
}
Console.WriteLine("sum of the list is "+sum);
Console.WriteLine("avg of the list is "+(sum/n));
Console.WriteLine("minimum of the list is "+min);
Console.WriteLine("maximum of the list is "+max);
