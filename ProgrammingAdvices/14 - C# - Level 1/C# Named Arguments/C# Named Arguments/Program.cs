using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace C__Named_Arguments
{
    internal class Program
    {
        static int Sum(int Num1, int Num2)

        {
            return Num1 + Num2;
        }

        static int Sum(int Num1, int Num2, int Num3)

        {
            return Num1 + Num2 + Num3;
        }
        static int Sum(int Num1, int Num2, int Num3, int Num4)

        {
            return Num1 + Num2 + Num3 + Num4;
        }

  

        static string GetString(string str1, string str2, String str3)
        {
            return str1 + str2 + str3;
        }

      static   int ReadInt()
        {
            int x;
            bool ErrorInput = true;
            try
            {
                // Console.WriteLine(arr[3543]);
                ErrorInput = !int.TryParse(Console.ReadLine(), out x);
                if (ErrorInput)
                     throw new Exception("Invalid integer input.");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine("Please Enter Int Again.a: ");
                x = ReadInt();
            }
            return x;
        }

        static void Main(string[] args)
        {

            Console.WriteLine(GetString(str3: "03", str1: "01", str2: "02"));

            //  int[] arr = { 543, 654, 3453654, 543235, 65, 46, 3, 4, 65, 4, 6, 47, 64, 5354 };
            int x;

            Console.WriteLine("Please Enter Int: ");
            x = ReadInt();

        }
    }
}
