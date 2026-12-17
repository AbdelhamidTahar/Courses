using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string Fullname = "ABDELHAMIDTAHAR";

            Console.WriteLine(Fullname.Length);
            Console.WriteLine(Fullname.Substring(10,5));
            Console.WriteLine(Fullname.ToLower());
            Console.WriteLine(Fullname.ToUpper());
            Console.WriteLine(Fullname[9]);
            Console.WriteLine(Fullname.Insert(9,"pp"));
            Console.WriteLine(Fullname.IndexOf("a"));
            Console.WriteLine(Fullname.LastIndexOf("TAHAR"));
            Console.WriteLine(Fullname.Contains("TAHAR"));

            Console.WriteLine(Fullname);

            Fullname = "Ali,Mohamed,jack,Sane";

            string[] Names = Fullname.Split(',');
            Console.WriteLine(Names[0]);
            Console.WriteLine(Names[1]);
            Console.WriteLine(Names[2]);

            Console.WriteLine(Fullname);



            string S3 = "  Abu  -Hadhou   d  ";
            Console.WriteLine(S3.Trim());
            Console.WriteLine(S3.TrimStart());
            Console.WriteLine(S3.TrimEnd());

            Console.WriteLine(S3);


            string Namess = $"Names is: {Fullname}, {S3}, Code: 9999 {1+99}";
            Namess = "Names is: "+" " + Fullname + " , "+ S3+" " + "Code: " + 1 + 99;
            Console.WriteLine(Namess);

            

        }
    }
}
