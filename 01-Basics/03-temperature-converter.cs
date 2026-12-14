using System;
using System.Collections.Generic;

// Question 03: Temperature Converter
// Task: Convert Celsius to Fahrenheit and Fahrenheit to Celsius.

Console.WriteLine("enter the celcius degree :");
float c = float.Parse(Console.ReadLine());
Console.WriteLine($"{c} degree celcius is :" + ((c*(9f/5f))+32) + " Fahrenheit" );
Console.WriteLine("enter the Fahrenheit degree :");
float f = float.Parse(Console.ReadLine());
Console.WriteLine($"{f} degree Fahrenheit is :" + ((f-32)*(5f/9f)) + " Celcius");
