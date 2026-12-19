

using System;

namespace learn_Input_From_User
{
    internal class Program
    {


        static void Main(string[] args)
        {



            int Age = Console.Read();
            Console.WriteLine(Age);



            Console.Write("Please Enter Your Age: ");

            string AgeAsString = Console.ReadLine();

            // if string invalid return exp error.
            Age = Convert.ToInt32(AgeAsString);

            // if string invalid return exp error.
            Age = int.Parse(AgeAsString);

            // if streing invalid return 0 not error.
            int.TryParse(AgeAsString, out Age);

            Console.WriteLine(Age);
        }
    }
}
