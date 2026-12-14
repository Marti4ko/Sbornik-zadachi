using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi._03_Linear_Algorithms
{
    internal class Task010
    {
        public static void Run()
        {
            //стр. 30/10 зад.
            //Лице на триъгълник по Хероновата формула
            double a, b, c, p, S;

            Console.Write("Въведете стойност за а: ");
            a = double.Parse(Console.ReadLine());

            Console.Write("Въведете стойност за b: ");
            b = double.Parse(Console.ReadLine());

            Console.Write("Въведете стойност за c: ");
            c = double.Parse(Console.ReadLine());

            p = (a + b + c) / 2;

            S = Math.Sqrt(p * (p - a) * (p - b) * (p - c));

            Console.WriteLine($"Лицето на триъгълника е: {S} cm2");
            Console.ReadKey();
        }
    }
}
