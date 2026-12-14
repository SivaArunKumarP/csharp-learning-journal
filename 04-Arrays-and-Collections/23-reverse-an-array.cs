using System;
using System.Collections.Generic;

// Question 23: Reverse an Array
// Task: Reverse an array without using built-in reverse methods.

List<int> l = [1,2,3,4,5,6];
int n = l.Count;
List<int> reverserd=[];
for (int i = n-1; i >= 0; i--)
{
   reverserd.Add(l[i]);
}
Console.WriteLine("reversed list is :"+ string.Join(',',reverserd));
