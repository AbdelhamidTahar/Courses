using System;

namespace Main
{
    internal class Program
    {
        static void Main()
        {

            DateTime Date1 = new DateTime(2002, 04, 10, 00, 00, 00);
            DateTime Date2 = DateTime.Now;

            TimeSpan Time1 = new TimeSpan(14, 06, 50);
            TimeSpan Time2 = default(TimeSpan);

            Console.WriteLine(Date1.ToString("dd/MM/yyyy-HH:mm:ss"));
            Console.WriteLine(Date2.ToString("dd/MM/yyyy-HH:mm:ss"));
            Console.WriteLine(Time1.ToString());
            Console.WriteLine(Time2.ToString());


            //======================================================================================
            // Date - Date = Deffererene Time Bitween To date.
            Console.WriteLine(Date1 - Date2);
            Console.WriteLine(Date2 - Date1);
            // Is the Same.
            Console.WriteLine(Date2.Subtract(Date1));
            Console.WriteLine(Date1.Subtract(Date2));
            //======================================================================================

            


            //======================================================================================
            //Date - TimeSpan = Date;
            Console.WriteLine(Date1 - Time1);
            Console.WriteLine(Date2 - Time2);
            // Is the Same.
            Console.WriteLine(Date1.Subtract(Time1));
            Console.WriteLine(Date1.Subtract(Time2));
            //======================================================================================




            //======================================================================================
            // Time - Time = Time.
            Console.WriteLine(Time1 - Time2);
            Console.WriteLine(Time2 - Time1);
            // is the same.
            Console.WriteLine(Time1.Subtract(Time2));
            Console.WriteLine(Time2.Subtract(Time1));
            
            //Time + Time = Time.
            Console.WriteLine(Time1 + Time2);
            Console.WriteLine(Time2 + Time1);
            // is the same.
            Console.WriteLine(Time1.Add(Time2));
            Console.WriteLine(Time2.Add(Time1));

            //======================================================================================

        }
    }
}