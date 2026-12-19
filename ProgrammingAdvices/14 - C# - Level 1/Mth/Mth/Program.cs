using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;


class Person
{
    int _age;
   public int age
    {
       private set
        {
            _age=value;
        }
        get
        {
            return _age;
        }
    }
}

namespace Mth
{
    internal class Program
    {

        Person xmm = new Person();
        void b()
        {
            Console.WriteLine(xmm.age);
        }
        
        static void Main(string[] args)
        {
            Console.WriteLine(Math.Min(12, 7567));
            Console.WriteLine(Math.Max(12, 7567));
            Console.WriteLine(Math.Sqrt(64));
            Console.WriteLine(Math.Abs(-7567.654d));


            // only floating input
            // we return error when input int on not floating number.
            Console.WriteLine(Math.Round(1.5));
            Console.WriteLine(Math.Round(1.6));
            Console.WriteLine(Math.Ceiling(1.4));
            Console.WriteLine(Math.Ceiling(1.9));
            Console.WriteLine(Math.Ceiling(1f));

            Person adel = new Person();
           Console.WriteLine( adel.age);

        }
    }
}
