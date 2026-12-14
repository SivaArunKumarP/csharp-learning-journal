using System;
using System.Collections.Generic;

// Question 07: Largest of Three
// Task: Find the largest among three user-entered numbers.

Console.WriteLine("enter the numbers:");
int x = int.Parse(Console.ReadLine());
int y = int.Parse(Console.ReadLine());
int z = int.Parse(Console.ReadLine());
int largest = x;

if (y > largest)
{
    largest = y;
}

if (z > largest)
{
    largest = z;
}

Console.WriteLine($"Largest number is {largest}");