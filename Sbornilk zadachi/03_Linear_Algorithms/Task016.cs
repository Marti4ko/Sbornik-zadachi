using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi._03_Linear_Algorithms
{
    internal class Task016
    {
        public static void Run()
        {
            //стр. 30/16 зад.
            //Изразът, който са ни дали, реално е за намиране на det(A) на 
            //матрица 3х3

            Console.Write("а = ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("b = ");
            double b = double.Parse(Console.ReadLine());

            Console.Write("c = ");
            double c = double.Parse(Console.ReadLine());

            Console.Write("d = ");
            double d = double.Parse(Console.ReadLine());

            Console.Write("e = ");
            double e = double.Parse(Console.ReadLine());

            Console.Write("f = ");
            double f = double.Parse(Console.ReadLine());

            Console.Write("аg = ");
            double g = double.Parse(Console.ReadLine());

            Console.Write("h = ");
            double h = double.Parse(Console.ReadLine());

            Console.Write("i = ");
            double i = double.Parse(Console.ReadLine());

            double det = a * (e * i - f * h) + b * (f * g - d * i) + c * (d * h - e * g);
            Console.WriteLine($"det(A) = {det}");
            Console.ReadKey();
        }
    }
}
