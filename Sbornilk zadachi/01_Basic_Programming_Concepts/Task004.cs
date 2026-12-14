using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi._01_Basic_Programming_Concepts
{
    internal class Task004
    {
        public static void Run()
        {
            //стр. 22/4 зад.
            //Задача за преобразуване на алгебрични изрази в аритметични 
            double a, b, c, d, x, y, z;

            Console.Write("a= ");
            a = double.Parse(Console.ReadLine());

            Console.Write("b= ");
            b = double.Parse(Console.ReadLine());

            Console.Write("c= ");
            c = double.Parse(Console.ReadLine());

            Console.Write("d= ");
            d = double.Parse(Console.ReadLine());

            Console.Write("x= ");
            x = double.Parse(Console.ReadLine());

            Console.Write("y= ");
            y = double.Parse(Console.ReadLine());

            Console.Write("z= ");
            z = double.Parse(Console.ReadLine());

            double resA = ((b - a) / (2 * b + c)) * (c - a) * Math.Cos(x);
            double resB = Math.Pow(x + 2, Math.Pow(y + 1, z + 3));
            double resC = Math.PI - x / 2 - 3 * x * x / 2 - 4 * Math.Pow(x, 3) / (3 * 2);
            double resD = Math.Pow((y + 6 * a - 2) / (3 * (x + 6)), 6) - z / z + 7 * b;
            double resE = (x + y) / (z + z / (x + (z / y - x)));
            double resF = 8 * Math.Cos(x) + Math.Pow(x, 5) * (1 + (y + c / d) / (x + c / d)) * Math.Tan(x) + 7;

            Console.WriteLine(resA);
            Console.WriteLine(resB);
            Console.WriteLine(resC);
            Console.WriteLine(resD);
            Console.WriteLine(resE);
            Console.WriteLine(resF);
            Console.ReadKey();
        }
    }
}
