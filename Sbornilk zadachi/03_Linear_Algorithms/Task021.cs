using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi._03_Linear_Algorithms
{
    internal class Task021
    {
        public static void Run()
        {
            //стр. 33/21 зад.
            //Какво ще изведе програмата

            //Първият израз е синтактически грешен

            int a = 4, b = 3, c = 2;
            Console.WriteLine(a > b && b > c);

            a = 4; b = 3; c = 5;
            Console.WriteLine(a > b && b > c);
            Console.ReadKey();
        }
    }
}
