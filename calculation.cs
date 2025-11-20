using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_4
{
    public class Calculation
    {
        public double GetPercentage(int marks, int total)
        {
            if (total == 0)
            {
                return 0;
            }

            return (double)marks / total * 100;
        }
    }
}
