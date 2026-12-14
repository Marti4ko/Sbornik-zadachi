using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi._03_Linear_Algorithms
{
    internal class Task009
    {
        public static void Run()
        {
            //стр. 30/9 зад.
            //Изчисляване на по-голямо от две числа
            double x1, x2, y = 0;
            Console.Write("Въведете стойност за х1: ");
            x1 = double.Parse(Console.ReadLine());

            Console.Write("Въведете стойност за х2: ");
            x2 = double.Parse(Console.ReadLine());

            //чрез математически израз
            //y = 0.5*(x1+x2+Math.Abs(x1-x2));

            //чрез условната операция (тернарен оператор)
            y = x1 > x2 ? x1 : x2;

            Console.WriteLine($"По-голямото число е: {y}");
            Console.ReadKey();
        }
    }
}
