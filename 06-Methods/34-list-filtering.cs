using System;
using System.Collections.Generic;

// Question 34: List Filtering
// Task: Store 20 integers in a list and create a new list containing only even numbers.

List<int> numbers=[1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,26,17,18,19,20];
static List<int> even(List<int> numbers)
{
   int n = numbers.Count;
   List<int> evnumber=[];
   for (int i = 0; i < n; i++)
   {
      if (numbers[i]%2==0) evnumber.Add(numbers[i]) ;
   }
   return evnumber;
}
List<int> res= even(numbers);
Console.WriteLine("even numbers in list are :"+ string.Join(',',res));
