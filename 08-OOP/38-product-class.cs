using System;
using System.Collections.Generic;

// Question 38: Product Class
// Task: Create a Product class with product ID, product name and price. Implement a default constructor and parameterized constructors to initialise product details. Create objects using each constructor.

Product p1 = new Product();

p1.ProductID = 101;
p1.ProductName = "Soap";
p1.Price = 65;

Product p2 = new Product(119, "Bottle", 249);

p1.DisplayDetails();
p2.DisplayDetails();

class Product
{
    public int ProductID;
    public string ProductName = "";
    public int Price;

    public Product()
    {
        Console.WriteLine("New product created.");
    }

    public Product(int ID, string Name, int amount)
    {
        ProductID = ID;
        ProductName = Name;
        Price = amount;

        Console.WriteLine($"Product {ProductName} added successfully.");
    }

    public void DisplayDetails()
    {
        Console.WriteLine(
            $"ID: {ProductID} | Name: {ProductName} | Price: {Price}"
        );
    }
}
