using System;
using System.Collections.Generic;

// Question 05: Salary Calculator
// Task: Accept basic salary, HRA and DA. Calculate gross salary and display a formatted salary breakdown.

Console.WriteLine("enter the basic salary:");
float basic = float.Parse(Console.ReadLine());
Console.WriteLine("enter the HRA rate (0-1):");
float HRA = float.Parse(Console.ReadLine());
Console.WriteLine("enter the DA rate (0-1):");
float DA = float.Parse(Console.ReadLine());
Console.WriteLine("the gross salary for you is rupees "+(basic + (basic*HRA) + (basic*DA)));
