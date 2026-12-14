using System;
using System.Collections.Generic;

// Question 29: Calculator Using Methods
// Task: Create separate methods for addition, subtraction, multiplication and division.
static int ADD(int a,int b)
{
   return a+b;
}
static int SUBTRACT(int a,int b)
{
   return a-b;
}
static int MULTIPLY(int a,int b)
{
   return a*b;
}
static float DIVIDE(float a,float b)
{
       if (b == 0)
    {
        Console.WriteLine("Division by zero is not allowed.");
        return 0;
    }

    return a / b;
}

Console.WriteLine(ADD(10,20));
Console.WriteLine(SUBTRACT(121,21));
Console.WriteLine(MULTIPLY(11,9));
Console.WriteLine(DIVIDE(450,4));
