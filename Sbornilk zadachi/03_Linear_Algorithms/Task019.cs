using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi._03_Linear_Algorithms
{
    internal class Task019
    {
        public static void Run()
        {
            //стр. 30/19 зад.
            //Kакво ще изведат следните програми?

            Program1();
            Console.WriteLine();
            Program2();

            Console.ReadKey();
        }
        public static void Program1()
        {
            int a = 4, b, c;
            Console.WriteLine("Program1:");
            a *= 7 - 5; Console.WriteLine("\na=" + a);
            a *= b = c = 3; Console.WriteLine("\na=" + a);
            a = b += a; Console.WriteLine("\na=" + a);
            a = c += b; Console.WriteLine("\na=" + a);
            a = b -= c; Console.WriteLine("\na=" + a);
        }
        public static void Program2()
        {
            int a = 4, b = 2, c = 0;
            Console.WriteLine("Program2:");
            a = b = 1; b = a++ - 1; Console.WriteLine("\na=" + a + " b=" + b);
            c -= -a++ + ++b; Console.WriteLine("\na=" + a + " c=" + c);
            c = a / ++a; Console.WriteLine("\nc=" + c);
        }
    }
}
