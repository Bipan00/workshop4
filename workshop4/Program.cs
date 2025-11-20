using System;

class Program
{
    static void Main(string[] args)
    {
        // Create two objects of Student
        Student s1 = new Student();
        Student s2 = new Student();

        // Assign values to instance fields (different for each object)
        s1.name = "John";
        s1.age = 20;
        s1.studentId = "S001";

        s2.name = "Emily";
        s2.age = 22;
        s2.studentId = "S002";

        // Display values of both objects
        Console.WriteLine(" Student 1 Details ");
        Console.WriteLine("Name: " + s1.name);
        Console.WriteLine("Age: " + s1.age);
        Console.WriteLine("Student ID: " + s1.studentId);

        Console.WriteLine("\nStudent 2 Details ");
        Console.WriteLine("Name: " + s2.name);
        Console.WriteLine("Age: " + s2.age);
        Console.WriteLine("Student ID: " + s2.studentId);

        // Print static field
        Console.WriteLine("\nSchool Name (Static Field): " + Student.schoolName);

        // Create object of Calculator
        Calculator calc = new Calculator();

        // Call PrintWelcome()
        calc.PrintWelcome();

        // Call Add method
        int sum = calc.Add(10, 20);
        Console.WriteLine("Addition Result: " + sum);

        // Call Multiply method with two parameters
        int product1 = calc.Multiply(5, 3);
        Console.WriteLine("Multiplication (5 * 3): " + product1);

        // Call Multiply method with only one parameter (uses default 1)
        int product2 = calc.Multiply(7);
        Console.WriteLine("Multiplication (7 * default 1): " + product2);

        // Create object of ParameterDemo
        ParameterDemo obj = new ParameterDemo();

        //  Calling Increase(ref int) 
        int value = 20;
        obj.Increase(ref value);
        Console.WriteLine("Value after Increase: " + value);

        // Calling GetFullName(out string)
        string myName;
        obj.GetFullName(out myName);
        Console.WriteLine("Full Name: " + myName);

        //  Calling SumAll(params int[]) 
        int result = obj.SumAll(5, 10, 15, 20);
        Console.WriteLine("Sum of all numbers: " + result);

        // Create object using default constructor
        Player p1 = new Player();

        // Print field values of first object (they will be default values)
        Console.WriteLine("Player 1 Details:");
        Console.WriteLine("Name: " + p1.playerName);
        Console.WriteLine("Level: " + p1.level);
        Console.WriteLine("Health: " + p1.health);

        Console.WriteLine();

        // Create object using parameterized constructor
        Player p2 = new Player("Alex", 5, 100);

        // Print field values of second object
        Console.WriteLine("Player 2 Details:");
        Console.WriteLine("Name: " + p2.playerName);
        Console.WriteLine("Level: " + p2.level);
        Console.WriteLine("Health: " + p2.health);

        // ---- Part 1: Enum + Day input ----

        Console.Write("Enter the day: ");
        string day = Console.ReadLine().Trim();

        DayType dayType;

        // Friday & Saturday are weekend in Nepal
        if (day.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
            day.Equals("Saturday", StringComparison.OrdinalIgnoreCase))
        {
            dayType = DayType.Weekend;
        }
        else
        {
            dayType = DayType.Weekday;
        }

        Console.WriteLine($"It is: {dayType}");

        // ---- Part 2: Record Book ----

        Book book1 = new Book("C# Fundamentals", "John Doe", 750.50);

        // using with expression to modify title & price
        Book book2 = book1 with { title = "Advanced C#", price = 999.99 };

        // print first object
        Console.WriteLine("\nFirst Book:");
        Console.WriteLine(book1);

        // deconstruct second object
        var (title, author, price) = book2;

        Console.WriteLine("\nDeconstructed Second Book:");
        Console.WriteLine($"Title: {title}");
        Console.WriteLine($"Author: {author}");
        Console.WriteLine($"Price: {price}");

        Console.Write("Enter marks: ");
        int.TryParse(Console.ReadLine(), out int marks);

        Console.Write("Enter total marks: ");
        int.TryParse(Console.ReadLine(), out int total);

        double percentage = (double)marks / total * 100;

        Console.WriteLine($"Percentage = {percentage}");
    }
}