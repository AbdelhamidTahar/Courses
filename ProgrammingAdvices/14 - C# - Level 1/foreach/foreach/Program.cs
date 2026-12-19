using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Cache;
using System.Text;
using System.Threading.Tasks;


class b
{
   public  int x = 8;
    public int y = 10;
}

namespace @foreach
{
    internal class Program
    {

        readonly int Age;
        static void Main(string[] args)
        {
            char[] Gendars = { 'm', 'm', 'f', 'f', 'w', 'm', 'f', 'f','f','f'};

            int Male = 0, Famel = 0;

            

            foreach( char c in Gendars)
            {
                if (c == 'm')
                    Male++;
                else if(c == 'f')
                    Famel++;
            }
            
            for (int i = 0; i < Gendars.Length - 1;i++)
            {

                Console.WriteLine(Gendars[i]);
            }

            Console.WriteLine(Male);
            Console.WriteLine(Famel);

            Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++++++++");


            int[] Numbers = { 432, 6547, 4, 43, 53, 6, 7, 65 };

            Console.WriteLine(Gendars.Min());
            Console.WriteLine(Gendars.Max());
            Console.WriteLine(Gendars.Count());
            Console.WriteLine(Numbers.Sum());
            Console.WriteLine(Numbers.Average());

            b[] bb = new b[67];

            for (int i = 0; i < bb.Length - 1; i++)
            {
                bb[i] = new b();
            }


            bb[10].x = 1000;
            bb[10].y = 1000;


            // error can't compare bye objects.
            //Console.WriteLine(bb.Min());
        }
    }
}
