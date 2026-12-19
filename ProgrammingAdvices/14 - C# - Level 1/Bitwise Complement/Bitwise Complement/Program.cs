using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bitwise_Complement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 5;

            Console.WriteLine(x);
            Console.WriteLine(~x);
            Console.WriteLine(~(-x));
            Console.WriteLine(x);

            int i = 0;

            while (i < 5)
            {
                i++;
                if (i == 3)
                    continue;
                Console.WriteLine(i);

            }

            int[] uio = new int[4564];

            // error because out of the range.
            // Console.WriteLine(uio[4565]);


            //declared array.
            int[] bb;
            //set how many element in array.
            bb = new int[4] { 678, 567, 44, 88 };
            Console.WriteLine(bb[3]);

            Console.WriteLine(bb.Length);

            // Must Same length.
            int[,] TowDArray = { { 23, 65, 876, 543 }, { 67, 432, 5, 4 },{3654,5435,76578,8998 } };

            int[,] yyy = new int[53, 77];

            Console.WriteLine(TowDArray.GetLength(0));
            Console.WriteLine(TowDArray.GetLength(1));
            Console.WriteLine(TowDArray.Length);
        }
    }
}
