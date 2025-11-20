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
        internal class ParameterDemo
        {
            // Method 1: Increase number by 10 using ref
            public void Increase(ref int number)
            {
                number += 10;
            }

            // Method 2: Assign full name using out parameter
            public void GetFullName(out string fullname)
            {
                fullname = "Bristi Thapa"; // change if needed
            }

            // Method 3: Sum all numbers using params
            public int SumAll(params int[] numbers)
            {
                int sum = 0;
                foreach (int n in numbers)
                {
                    sum += n;
                }
                return sum;
            }
        }
    }

}
