namespace Week_4
{
    using System;
    using Week_4.Week4;

    namespace ConsoleApp
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                // Task 1: 
                // Create two Student objects
                Student s1 = new Student();
                Student s2 = new Student();

                // Assign instance field values
                s1.name = "Bristi";
                s1.age = 20;
                s1.course = "Software Engineering";

                s2.name = "Monsoon";
                s2.age = 21;
                s2.course = "Computer Science";

                // Display values for first student
                Console.WriteLine("---- Student 1 ----");
                Console.WriteLine("Name: " + s1.name);
                Console.WriteLine("Age: " + s1.age);
                Console.WriteLine("Course: " + s1.course);

                // Display values for second student
                Console.WriteLine("\n---- Student 2 ----");
                Console.WriteLine("Name: " + s2.name);
                Console.WriteLine("Age: " + s2.age);
                Console.WriteLine("Course: " + s2.course);

                // Print static field
                Console.WriteLine("\nCollege Name (Static Field): " + Student.collegeName);




                // Task 2: 
                // Create object of Calculator
                Calculator calc = new Calculator();

                // Call welcome method
                calc.PrintWelcome();

                // Call Add method
                int sum = calc.Add(10, 20);

                // Call Multiply method (both parameters)
                int product1 = calc.Multiply(5, 3);

                // Call Multiply method using default parameter
                int product2 = calc.Multiply(7);

                // Print the results
                Console.WriteLine("Addition Result: " + sum);
                Console.WriteLine("Multiplication (5 * 3): " + product1);
                Console.WriteLine("Multiplication (7 * default 1): " + product2);





                // Task 3: 
                // Create object
                ParameterDemo demo = new ParameterDemo();

                // 1. Calling Increase(ref)
                int value = 5;
                demo.Increase(ref value);
                Console.WriteLine("Value after Increase: " + value);

                // 2. Calling GetFullName(out)
                demo.GetFullName(out string name);
                Console.WriteLine("Full Name: " + name);

                // 3. Calling SumAll(params)
                int total = demo.SumAll(10, 20, 30, 40);
                Console.WriteLine("Sum of all numbers: " + total);




                // Task 4: 
                // Creating object using default constructor
                Player p1 = new Player();
                Console.WriteLine("Player 1: " + p1.playerName + ", " + p1.level + ", " + p1.health);

                // Creating object using parameterized constructor
                Player p2 = new Player("Archer", 5, 90);
                Console.WriteLine("Player 2: " + p2.playerName + ", " + p2.level + ", " + p2.health);



                //task 5: 
                //part 1: Enum
                Console.Write("Enter a day (e.g., Sunday): ");
                string inputDay = Console.ReadLine().Trim().ToLower();

                DayType dayType;

                if (inputDay == "friday" || inputDay == "saturday")
                {
                    dayType = DayType.Weekend;
                }
                else
                {
                    dayType = DayType.Weekday;
                }

                Console.WriteLine("It is: " + dayType);
                Console.WriteLine();

                // PART 2: Record Book

                Book book1 = new Book("The Alchemist", "Paulo Coelho", 499.99);

                Book book2 = book1 with { title = "Mastery", price = 599.50 };

                Console.WriteLine("Book 1 Details:");
                Console.WriteLine(book1);
                Console.WriteLine();

                var (title, author, price) = book2;

                Console.WriteLine("Book 2 Details (Deconstructed):");
                Console.WriteLine($"Title: {title}");
                Console.WriteLine($"Author: {author}");
                Console.WriteLine($"Price: {price}");




                // Task 6: 
                Console.Write("Enter marks: ");
                int.TryParse(Console.ReadLine(), out int marks);

                Console.Write("Enter total: ");
                int.TryParse(Console.ReadLine(), out int totalMarks);

                // Create object of Calculation class
                Calculation percentCalc = new Calculation();

                // BREAKPOINT 1: before calculation
                double percentage = percentCalc.GetPercentage(marks, totalMarks);

                // BREAKPOINT 2: after calculation
                Console.WriteLine("Percentage: " + percentage);
            }
        }
    }
}