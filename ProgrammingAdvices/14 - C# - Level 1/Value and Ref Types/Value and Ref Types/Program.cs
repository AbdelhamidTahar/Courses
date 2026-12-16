
//ProgrammingAdvices.com
//Mohammed Abu-Hadhoud

using System;
using System.Runtime.InteropServices;

namespace Main
{

    internal class Program
    {
        enum enCategories2 : byte
        {
            Electronics = 1,
            Food = 5,
            Automotive = 6,
            Arts = 10,
            BeautyCare = 11,
            Fashion = 15
        }

        struct StudentStruct
        {
            public StudentStruct(int by = 0)
            {
                x = 0;
                y = 0;
            }


        public int x;
        public int y;
    }


        static void Main(string[] args)
        {

            DateTime StartDate = DateTime.Now;

            //Enum
            enCategories2 ENUMTEST = enCategories2.Automotive;
            Console.WriteLine(ENUMTEST);

            Nullable<int> i = null;

            //Byte

            byte b1 = 255;
            //  byte b2 = -128;// compile-time error: Constant value '-128' cannot be converted to a 'byte'
            sbyte sb1 = -128;
            sbyte sb2 = 127;
            Console.WriteLine("\nByte:");
            Console.WriteLine("Min={0} , Max={1}", Byte.MinValue, Byte.MaxValue);


            Console.WriteLine("\nSByte:");
            Console.WriteLine("Min={0} , Max={1}", SByte.MinValue, SByte.MaxValue);

            //Short
            short s1 = -32768;
            short s2 = 32767;
            // short s3 = 35000;//Compile-time error: Constant value '35000' cannot be converted to a 'short'

            ushort us1 = 65535;
            //  ushort us2 = -32000; //Compile-time error: Constant value '-32000' cannot be converted to a 'ushort'

            Console.WriteLine("\nShort:");
            Console.WriteLine("Min={0} , Max={1}", Int16.MinValue, Int16.MaxValue);

            Console.WriteLine("\nUShort:");
            Console.WriteLine("Min={0} , Max={1}", UInt16.MinValue, UInt16.MaxValue);

            //int
            int p = -2147483648;
            int j = 2147483647;
            //  int k = 4294967295; //Compile-time error: Cannot implicitly convert type 'uint' to 'int'.

            uint ui1 = 4294967295;
            // uint ui2 = -1; //Compile-time error: Constant value '-1' cannot be converted to a 'uint'

            Console.WriteLine("\nInt:");
            Console.WriteLine("Min={0} , Max={1}", Int32.MinValue, Int32.MaxValue);

            Console.WriteLine("\nUInt:");
            Console.WriteLine("Min={0} , Max={1}", UInt32.MinValue, UInt32.MaxValue);

            //Long
            long l1 = -9223372036854775808;
            long l2 = 9223372036854775807;

            ulong ul1 = 18223372036854775808ul;
            ulong ul2 = 18223372036854775808UL;

            Console.WriteLine("\nLong:");
            Console.WriteLine("Min={0} , Max={1}", Int64.MinValue, Int64.MaxValue);

            Console.WriteLine("\nULong:");
            Console.WriteLine("Min={0} , Max={1}", UInt64.MinValue, UInt64.MaxValue);


            //Float
            float f1 = 123456.5F;
            float f2 = 1.123456f;

            Console.WriteLine("\nFloat:");
            Console.WriteLine("Min={0} , Max={1}", float.MinValue, float.MaxValue);


            //double
            double d1 = 12345678912345.5d;
            double d2 = 1.123456789123456d;

            Console.WriteLine("\nDouble:");
            Console.WriteLine("Min={0} , Max={1}", double.MinValue, double.MaxValue);



            //Decimal
            //The decimal type has more precision and a smaller range
            //than both float and double,
            //and so it is appropriate for financial and monetary calculations.
            decimal d3 = 123456789123456789123456789.5m;
            decimal d4 = 1.1234567891345679123456789123m;

            Console.WriteLine("\nDecimal:");
            Console.WriteLine("Min={0} , Max={1}", decimal.MinValue, decimal.MaxValue);


            //Scientific Notation
            //Use e or E to indicate the power of 10 
            //as exponent part of scientific notation with float, double or decimal.

            double d = 0.12e2d;
            Console.WriteLine(d);  // 12;

            float f = 123.45e-2f;
            Console.WriteLine(f);  // 1.2345

            decimal m = 1.2e6m;
            Console.WriteLine(m);// 1200000



            //hex & Binary
            int hex = 0x2AABFD;
            int binary = 0b_001010101010101111111101;

            Console.WriteLine("2AABFD: {0}", hex);
            Console.WriteLine(binary);

            Console.ReadKey();

            //anonymoustype
            var Student = new
            {
                Age = 24,
                FirstName = "ABDELHAMID",
                LASTNAME = "TAHAR"
            };


            StudentStruct s =default( StudentStruct);
           
            Console.WriteLine(s);


            dynamic MyDynamic;
           
            MyDynamic = 14;
            Console.WriteLine("The value Is: {0} The type Is: {1}. ", MyDynamic, MyDynamic.GetType());
           
            MyDynamic = "Hello";
            Console.WriteLine("The value Is: {0} The type Is: {1}. ", MyDynamic, MyDynamic.GetType());

            MyDynamic = true;
            Console.WriteLine("The value Is: {0} The type Is: {1}. ", MyDynamic, MyDynamic.GetType());

            DateTime Date1 = new DateTime(2026, 12, 15,6,18,55,DateTimeKind.Utc);
            Console.WriteLine(Date1);
            Console.WriteLine(DateTime.Now);
            Date1 = DateTime.Now;
            string DateToString = Date1.ToString("dd==mm==yyyy");
            Console.WriteLine(DateToString);
            DateTime Date2 = new DateTime(2026, 12, 15, 6, 18, 55, DateTimeKind.Utc);



            DateTime EndDate = DateTime.Now;
            // is type of time 
            // ex date1 - date2 = date2.ticks - date1.ticks = total ticks (long).
            // and cover total ticks to TimeSpan Struct.
            TimeSpan u = EndDate - StartDate;
            Console.WriteLine(EndDate - StartDate);
           Console.WriteLine( StartDate.Ticks);
            // 1 tick = 100 nenoseconde.
            StartDate = DateTime.Today;


            DateTime FullDateAndTimeInLocaly = DateTime.Now;
            DateTime FullDateOnlyLocaly = DateTime.Today;
            DateTime FullDateAndTimeGolably = DateTime.UtcNow;
            DateTime MinDateAndTime = DateTime.MinValue;
            DateTime MaxDateAndTime = DateTime.MaxValue;

            

            Console.WriteLine("Full Date And Time Localy: {0}", FullDateAndTimeInLocaly);
            Console.WriteLine("Full DateOnly Localy     : {0}", FullDateOnlyLocaly);
            Console.WriteLine("Full Date And Time UTC   : {0}", FullDateAndTimeGolably);
            Console.WriteLine("MIN Value Date And Time  : {0}", MinDateAndTime);
            Console.WriteLine("MAX Value Date And Time  : {0}", MaxDateAndTime);
           
            Console.WriteLine("Min Ticks Value: {0}", DateTime.MinValue.Ticks);
            Console.WriteLine("Min Ticks Value: {0}", DateTime.MaxValue.Ticks);

            TimeSpan k = new TimeSpan();

            DateTime l = DateTime.Now;
            l.Add(k);
         

            Console.WriteLine(k);


        }
    }
}
