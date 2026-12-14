using System;
using System.Collections.Generic;

// Question 24: Second Largest Element
// Task: Find the second-largest distinct element in an array.

List<int> l = [1,1,1,2,5,4,3];
int n = l.Count;
List<int> unique=[];
foreach (int num in l)
{
   if (!unique.Contains(num))
   {
      unique.Add(num);
   }
}
int m =unique.Count;
Console.WriteLine("distinct list :"+ string.Join(',',unique));
for (int i = 0; i < m; i++)
{
   for (int j = 0; j < m -i- 1; j++)
   {
      if (unique[j] < unique[j+1])
      {
            (unique[j], unique[j+1]) = (unique[j+1], unique[j]);
        }
    }
}
Console.WriteLine("second largest :"+ unique[1]);
