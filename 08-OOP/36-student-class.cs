using System;
using System.Collections.Generic;

// Question 36: Student Class
// Task: Create a Student class with the following attributes: student ID, name, age and department. Create three student objects, assign different values and display their details using a method named DisplayDetails().

Student s1 = new Student();
s1.ID = 157;
s1.Name = "Siva";
s1.Age = 22;
s1.Department = "Data Science";

Student s2 = new Student();
s2.ID = 158;
s2.Name = "Arun";
s2.Age = 21;
s2.Department = "Computer Science";

Student s3 = new Student();
s3.ID = 159;
s3.Name = "Karthik";
s3.Age = 22;
s3.Department = "Mathematics";

s1.DisplayDetails();
s2.DisplayDetails();
s3.DisplayDetails();

class Student
{
    public int ID;
    public string Name = "";
    public int Age;
    public string Department = "";

    public void DisplayDetails()
    {
        Console.WriteLine(
            $"ID: {ID} | Name: {Name} | Age: {Age} | Department: {Department}"
        );
    }
}
