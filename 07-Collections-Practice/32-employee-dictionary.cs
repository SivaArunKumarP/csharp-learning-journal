using System;
using System.Collections.Generic;

// Question 32: Employee Dictionary
// Task: Store employee IDs and names using Dictionary<int,string>. Search for an employee by ID.

 Dictionary<int, string> employees = [];
AddEmployee(employees, 101, "Karthik");
AddEmployee(employees, 102, "Divya");
AddEmployee(employees, 103, "Rahul");
SearchEmployee(employees, 101);
SearchEmployee(employees, 105);
static void AddEmployee(Dictionary<int, string> employees, int id, string name)
    {
   if (employees.TryAdd(id, name))
      {
         Console.WriteLine($"Added: ID {id} - {name}");
      }
   else
      {
         Console.WriteLine($"Employee ID {id} already exists.");
      }
    }
    static void SearchEmployee(Dictionary<int, string> employees, int id)
    {
        if (employees.TryGetValue(id, out string name))
        {
            Console.WriteLine($"Employee Found -> ID: {id}, Name: {name}");
        }
        else
        {
            Console.WriteLine($"Employee with ID {id} not found.");
        }
    }
