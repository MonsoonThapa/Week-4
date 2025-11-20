using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_4
{
    using System;

    namespace ConsoleApp
    {
        internal class Calculator
        {
            // Method 1: Prints a welcome message
            public void PrintWelcome()
            {
                Console.WriteLine("Welcome to the Calculator");
            }

            // Method 2: Adds two numbers and returns result
            public int Add(int num1, int num2)
            {
                return num1 + num2;
            }

            // Method 3: Multiplies two numbers
            // num2 is optional with default value = 1
            public int Multiply(int num1, int num2 = 1)
            {
                return num1 * num2;
            }
        }
    }

}
