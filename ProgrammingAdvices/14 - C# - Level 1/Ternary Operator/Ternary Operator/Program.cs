using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ternary_Operator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 16;
            string result = (16 % 2 == 0 ? "Even Number" : "Odd Number");
            Console.WriteLine(result);

        }
    }
}
