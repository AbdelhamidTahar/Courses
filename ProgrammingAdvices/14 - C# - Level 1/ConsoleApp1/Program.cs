using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DateTime StartDate = new DateTime(2025, 1, 31);
            DateTime StartDate1 = StartDate.AddMonths(1);

            Console.WriteLine(StartDate1.AddMonths(1));
        }
    }
}
