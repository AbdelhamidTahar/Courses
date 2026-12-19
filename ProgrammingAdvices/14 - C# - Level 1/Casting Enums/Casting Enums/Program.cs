using System;

namespace Main
{
    internal class Program
    {

        enum WeekDays
        {
            Monday,
            Tuesday,
            Wednesday,
            Thursday,
            Friday,
            Saturday,
            Sunday
        }

        static void Main(string[] args)
        {
            Console.WriteLine(WeekDays.Friday);

            WeekDays DayOfWeek = WeekDays.Thursday;

            Console.WriteLine(DayOfWeek);

            int DayOfWeekAsInt =  Convert.ToInt32( DayOfWeek);
            Console.WriteLine(DayOfWeekAsInt) ;


            WeekDays h = (WeekDays) 6;
            Console.WriteLine(h);

        }
    }
}
