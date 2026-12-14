using System;
using System.Collections.Generic;

// Question 04: Area Calculator
// Task: Calculate area of circle, rectangle and triangle based on user input.

Console.WriteLine("AREA OF TRIANGLE: ");
Console.WriteLine("Enter the height of triangle:");
float h = float.Parse(Console.ReadLine());
Console.WriteLine("Enter the base of triangle:");
float b = float.Parse(Console.ReadLine());
Console.WriteLine($"area of triangle is: "+ ((1f/2f)*b*h));
Console.WriteLine("AREA OF RECTANGLE: ");
Console.WriteLine("Enter the length of rectangle:");
float l = float.Parse(Console.ReadLine());
Console.WriteLine("Enter the breadth of rectangle:");
float br = float.Parse(Console.ReadLine());
Console.WriteLine($"area of rectangle is: "+ (br*l));
Console.WriteLine("AREA OF Circle: ");
Console.WriteLine("Enter the radius of circle:");
float r = float.Parse(Console.ReadLine());
Console.WriteLine($"area of circle is: "+ ((22f/7f)*r*r));
