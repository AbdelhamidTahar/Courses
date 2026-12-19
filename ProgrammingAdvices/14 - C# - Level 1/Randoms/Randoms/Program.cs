using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Randoms
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random MyRand = new Random();
            Console.WriteLine(MyRand.Next());
            Console.WriteLine(MyRand.Next(3));
    
           
            Console.WriteLine(MyRand.Next(int.MinValue,int.MaxValue));
            Console.WriteLine("INT MIN: {0}",int.MinValue);
            Console.WriteLine("INT MAX: {0}", int.MaxValue);

        }
    }
}
