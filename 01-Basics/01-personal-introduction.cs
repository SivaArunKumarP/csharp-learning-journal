using System;
using System.Collections.Generic;

// Question 01: Personal Introduction
// Task: Accept name, age, city and degree. Display a formatted introduction.


Console.WriteLine("enter your name:");
string name = Console.ReadLine();
Console.WriteLine("enter your age:");
int age = int.Parse(Console.ReadLine());
Console.WriteLine("enter your city:");
string city = Console.ReadLine();
Console.WriteLine("enter your degree:");
string degree = Console.ReadLine();
Console.WriteLine($"Hi my name is {name}, {age} years old. completed {degree} and currently living in {city}");
