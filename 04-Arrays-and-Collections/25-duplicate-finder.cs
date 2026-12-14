using System;
using System.Collections.Generic;

// Question 25: Duplicate Finder
// Task: Identify duplicate elements in an array.

List<int> numbers = [1, 1, 1, 2, 5, 4, 3];

List<int> unique = [];
List<int> duplicates = [];

foreach (int num in numbers)
{
    if (!unique.Contains(num))
    {
        unique.Add(num);
    }
    else if (!duplicates.Contains(num))
    {
        duplicates.Add(num);
    }
}

Console.WriteLine("Duplicate elements: " +
    string.Join(", ", duplicates));
