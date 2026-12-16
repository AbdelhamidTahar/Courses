using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Input_dates
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string DateasString = "12/13/2002";

            DateTime Date1 = DateTime.Parse(DateasString);
            Date1 = DateTime.Parse(DateasString, new CultureInfo("en-US"));
            Console.WriteLine(Date1.ToString("MM/dd/yyyy"));

            Date1 = DateTime.ParseExact(DateasString, "MM/dd/yyyy", new CultureInfo("en-US"));
            Console.WriteLine(Date1.ToString("MM/dd/yyyy"));

            DateTime.TryParse("31/12/2002", out Date1);
            Console.WriteLine(Date1.ToString("MM/dd/yyyy"));


            DateTime.TryParse("12/31/2002", out Date1);
            Console.WriteLine(Date1.ToString("MM/dd/yyyy"));
        }
    }
}
