using System;
using System.Collections.Generic;

// Question 30: Prime Number Method
// Task: Create a method that accepts an integer and returns whether it is prime.

static bool IsPrime(int a)
{
    if (a <= 1)
        return false;

    if (a == 2)
        return true;

    if (a % 2 == 0)
        return false;

    for (int i = 3; i <= a / i; i += 2)
    {
        if (a % i == 0)
            return false;
    }

    return true;
}

if (IsPrime(31))
{
    Console.WriteLine("Is prime");
}
else
{
    Console.WriteLine("Not a prime");
}
