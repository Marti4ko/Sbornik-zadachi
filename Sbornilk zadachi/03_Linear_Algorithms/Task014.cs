using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi._03_Linear_Algorithms
{
    internal class Task014
    {
        public static void Run()
        {
            //стр. 30/14 зад.
            //Да се състави алгоритъм за изчисляване на сумата S на аритметична
            //прогресия с първи член а1, разлика d, и брой на членовете n.
            //Формули: S=(a1-an)*n/2;  an=a1+(n-1)*d;

            Console.Write($"Въведете а1: ");
            double a1 = double.Parse(Console.ReadLine());

            Console.Write($"Въведете d: ");
            double d = double.Parse(Console.ReadLine());

            Console.Write($"Въведете n: ");
            double n = double.Parse(Console.ReadLine());

            double an = a1 + (n - 1) * d;

            double S = (a1 + an) * n / 2;

            Console.WriteLine($"S = {S}");
            Console.ReadKey();
        }
    }
}
