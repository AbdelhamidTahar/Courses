using System;


namespace Outputs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("this is my first line in this program.");

            Console.Write("Please Enter Your First Name: ");
            string FirstName = Console.ReadLine();

            Console.Write("Please Enter Your Last name: ");
            string Lastname = Console.ReadLine();


            Console.WriteLine("My First name is: " + FirstName + " My Last Name Is: " + Lastname);
            Console.WriteLine($"My First name is: {FirstName} My Last Name Is: {Lastname} ");
            Console.WriteLine("My Full Name is {0} {1}", FirstName, Lastname);

            Console.WriteLine("Back slach N: ");
            Console.Write("We Use Back Slach N with WriteLine here\n");

            Console.WriteLine("Tab: ");
            Console.WriteLine("T1\t\tt2");
            Console.WriteLine("\'");
            Console.WriteLine("\"");
            Console.WriteLine("\n\"ABDELHAMID \bTAHAR\"\n");
            Console.WriteLine("\a");
          
        }
    }
}
