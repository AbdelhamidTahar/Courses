using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayOfString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] arrs = { "aaa", "bbb", "ccc" };

            Console.WriteLine(arrs.Min());
            Console.WriteLine(arrs.Max());

            // eroor becase Average for integral not strings or char or object.
            //Console.WriteLine(arrs.Average());
        }
    }
}
