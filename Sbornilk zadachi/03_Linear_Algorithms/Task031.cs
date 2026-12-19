using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi._03_Linear_Algorithms
{
    internal class Task031
    {
        public static void Run()
        {
            //стр. 34/31 зад.
            Random rd = new Random();
            int x = rd.Next(1, 6);
            Console.Write("Намислих число, познай кое е то: ");
            int y = int.Parse(Console.ReadLine());
            while(true)
            {
                Console.Write("Опитай пак:");
                y = int.Parse(Console.ReadLine());
                if (x==y)
                {
                    Console.WriteLine("Ти позна. Браво!");
                    break;
                }
            }
            Console.ReadKey();
        }
    }
}
