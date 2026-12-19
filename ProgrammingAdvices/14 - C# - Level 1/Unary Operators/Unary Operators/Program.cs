using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Unary_Operators
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool Flag = true;
            int x = 5;
            Console.WriteLine(Flag);
            Console.WriteLine(!Flag);
            Console.WriteLine(+x);
            Console.WriteLine(-x);
            Console.WriteLine(++x);
            Console.WriteLine(x++);
            Console.WriteLine(--x);
            Console.WriteLine(x--);
            Console.WriteLine(x);
        }
    }
}
