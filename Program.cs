
using System;

class Program
{
    // Task 5: Greet method
    static void Greet(string name)
    {
        Console.WriteLine($"Hello, {name}!");
    }

    static void Main(string[] args)
    {
        // TASK 1: Variables
        Console.WriteLine("===== TASK 1: VARIABLES =====");

        string name = "John Doe";
        int age = 25;
        bool isAdmin = true;

        Console.WriteLine("Name: " + name);
        Console.WriteLine("Age: " + age);
        Console.WriteLine("Is Admin: " + isAdmin);


        // TASK 2: Even or Odd
        Console.WriteLine("\n===== TASK 2: EVEN OR ODD =====");

        Console.Write("Enter an integer: ");
        int number = Convert.ToInt32(Console.ReadLine());

        if (number % 2 == 0)
        {
            Console.WriteLine("Even");
        }
        else
        {
            Console.WriteLine("Odd");
        }


        // TASK 3: For Loop
        Console.WriteLine("\n===== TASK 3: FOR LOOP =====");

        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine(i);
        }


        // TASK 4: Arrays and Foreach
        Console.WriteLine("\n===== TASK 4: ARRAYS =====");

        int[] numbers = { 2, 4, 6, 8, 10 };

        int sum = 0;

        foreach (int element in numbers)
        {
            sum += element;
            Console.WriteLine(element);
        }

        Console.WriteLine("Sum of array elements: " + sum);


        // TASK 5: Methods
        Console.WriteLine("\n===== TASK 5: METHODS =====");

        Greet("Alice");
    }
}
