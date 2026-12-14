using System;
using System.Collections.Generic;

// Question 33: Word Counter
// Task: Accept a sentence and count the number of words.

static int WordCounter(string text)
{
    string[] words = text.Split(
        new char[] { ' ', '\t', '\n', '\r' },
        StringSplitOptions.RemoveEmptyEntries
    );

    return words.Length;
}

Console.WriteLine("Enter a sentence:");
string input = Console.ReadLine();

Console.WriteLine("Word count: " + WordCounter(input));