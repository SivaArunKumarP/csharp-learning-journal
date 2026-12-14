using System;
using System.Collections.Generic;

// Question 31: Student Marks Using List
// Task: Store marks using List<int>. Add, remove and display marks.

        List<int> marks = [];
        AddMark(marks, 70);
        AddMark(marks, 88);
        AddMark(marks, 95);
        DisplayMarks(marks);
        RemoveMark(marks, 88);
        DisplayMarks(marks);
    static void AddMark(List<int> marks, int mark)
    {
        marks.Add(mark);
        Console.WriteLine($"Added: {mark}");
    }
    static void RemoveMark(List<int> marks, int mark)
    {
        if (marks.Remove(mark))
        {
            Console.WriteLine($"Removed: {mark}");
        }
        else
        {
            Console.WriteLine($"Mark {mark} not found.");
        }
    }
    static void DisplayMarks(List<int> marks)
    {
        if (marks.Count == 0)
        {
            Console.WriteLine("No marks to display.");
            return;
        }
        Console.WriteLine("Student Marks: " + string.Join(", ", marks));
    }
