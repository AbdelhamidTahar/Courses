using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lambda
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Func<int, int, int, int> Result = (x, p, z) => x + x;
            int y = Result(7, 5, 7);
            Console.WriteLine(y);
            y <<= 1;
            y >>= 3;

            Console.WriteLine(5 << 5);


        }
    }
}
