using System;
using System.Collections.Generic;

// Question 35: Mini Contact Book
// Task: Create a console-based contact book supporting add, search, update and delete operations. Use collections and methods.

Dictionary<string, long> contacts = [];

static void AddNumber(
    Dictionary<string, long> contacts,
    string name,
    long number)
{
    contacts[name] = number;
    Console.WriteLine($"Added {name}: {number}");
}

static void SearchNumber(
    Dictionary<string, long> contacts,
    string name)
{
    if (contacts.TryGetValue(name, out long number))
    {
        Console.WriteLine($"{name}: {number}");
    }
    else
    {
        Console.WriteLine("Contact not found.");
    }
}

static void UpdateNumber(
    Dictionary<string, long> contacts,
    string name,
    long number)
{
    if (contacts.ContainsKey(name))
    {
        contacts[name] = number;
        Console.WriteLine($"Updated {name}: {number}");
    }
    else
    {
        Console.WriteLine("Contact not found.");
    }
}

static void DeleteNumber(
    Dictionary<string, long> contacts,
    string name)
{
    if (contacts.Remove(name))
    {
        Console.WriteLine("Contact deleted successfully.");
    }
    else
    {
        Console.WriteLine("Contact not found.");
    }
}

AddNumber(contacts, "Arun", 12345);
AddNumber(contacts, "Priya", 67890);
AddNumber(contacts, "Karthik", 54321);

SearchNumber(contacts, "Priya");

UpdateNumber(contacts, "Priya", 99999);

SearchNumber(contacts, "Priya");

DeleteNumber(contacts, "Arun");
