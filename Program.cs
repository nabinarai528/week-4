using System;

public class Program
{
    public static void Main()
    {
        //Task1
        Student s1 = new Student();
        s1.name = "Nabina";
        s1.age = 24;
        s1.course = "IT";

        Student s2 = new Student();
        s2.name = "Sajina";
        s2.age = 22;
        s2.course = "Information Technology";

        Console.WriteLine(" Student 1 ");
        Console.WriteLine("Name:" + s1.name);
        Console.WriteLine("Age:" + s1.age);
        Console.WriteLine("Course:" + s1.course);

        Console.WriteLine(" Student 2 ");
        Console.WriteLine("Name:" + s2.name);
        Console.WriteLine("Age:" + s2.age);
        Console.WriteLine("Course:" + s2.course);

        // FIXED newline
        Console.WriteLine("\nCollege Name (Static Field): " + Student.collegeName);


        //Task2
        Calculator calc = new Calculator();
        calc.PrintWelcome();

        int sum = calc.Add(10, 20);
        Console.WriteLine("Addition:" + sum);

        int product1 = calc.Multiply(5, 3);
        Console.WriteLine("Multiplication (5*3):" + product1);

        int product2 = calc.Multiply(7);
        Console.WriteLine("Multiplication (7 * default):" + product2);


        // Task3
        ParameterDemo demo = new ParameterDemo();

        int value = 5;
        demo.Increase(ref value);
        Console.WriteLine("Value after Increase:" + value);

        String myName;
        demo.GetFullName(out myName);
        Console.WriteLine("Full Name:" + myName);

        int total = demo.SumAll(10, 20, 30, 40);
        Console.WriteLine("Sum of all numbers:" + total);


        // Task4
        Player p1 = new Player();
        Console.WriteLine("Player 1 Details:");
        Console.WriteLine("Name:" + p1.playerName);
        Console.WriteLine("Level:" + p1.level);
        Console.WriteLine("Health:" + p1.health);

        Console.WriteLine("-------------------");

        Player p2 = new Player("Niru", 5, 100);
        Console.WriteLine("Player 2 details:");
        Console.WriteLine("Name:" + p2.playerName);
        Console.WriteLine("Level:" + p2.level);
        Console.WriteLine("Health:" + p2.health);


        // Task5
        Console.Write("Enter a day:");
        String inputDay = Console.ReadLine().Trim().ToLower();

        DayType dayType;

        if (inputDay == "friday" || inputDay == "saturday")
            dayType = DayType.Weekend;
        else
            dayType = DayType.Weekday;

        Console.WriteLine("It is: " + dayType);


        // Record Example
        Book b1 = new Book("c# Basics", "Oskar Nepal", 450.50);

        // FIXED with-expression
        Book b2 = b1 with { title = "Advanced c#", price = 550.75 };

        Console.WriteLine("\n---- First Book ---");
        Console.WriteLine($"Title: {b1.title}");
        Console.WriteLine($"Author: {b1.author}");
        Console.WriteLine($"Price: {b1.price}");

        var (title, author, price) = b2;

        Console.WriteLine("\n--- Second Book (Deconstructed) ---");
        Console.WriteLine($"Title: {title}");
        Console.WriteLine($"Author: {author}");
        Console.WriteLine($"Price: {price}");


        // Task6
        Console.Write("Enter marks: ");
        int marksValue;
        if (!int.TryParse(Console.ReadLine(), out marksValue))
        {
            Console.WriteLine("Invalid input for marks.");
            return;
        }

        Console.Write("Enter total: ");
        int totalValue;
        if (!int.TryParse(Console.ReadLine(), out totalValue))
        {
            Console.WriteLine("Invalid input for total.");
            return;
        }

        if (totalValue == 0)
        {
            Console.WriteLine("Total cannot be zero.");
            return;
        }

        double percentage = (double)marksValue / totalValue * 100;
        Console.WriteLine("Percentage = " + percentage);
    }
}
