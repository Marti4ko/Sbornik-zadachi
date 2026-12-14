using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi._03_Linear_Algorithms
{
    internal class Task008
    {
        public static void Run()
        {
            //стр. 28/8 зад.
            //Намиране на пълната повърхнина и обем на цилиндър
            //Формули: 
            //S=2*Pi*r*h+2*B ; V=Bh ; B=Pi*r^2 
            double S, V, B, h, r;

            Console.Write("r= ");
            r = double.Parse(Console.ReadLine());

            Console.Write("h= ");
            h = double.Parse(Console.ReadLine());

            B = Math.PI * r * r;
            V = B * h;
            S = 2 * Math.PI * r * h + 2 * B;

            Console.WriteLine($"Обемът на цилиндъра е: {V} cm3");
            Console.WriteLine($"Пълната повърхнина е: {S}");
            Console.ReadKey();
        }
    }
}
