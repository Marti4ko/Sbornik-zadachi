using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi._03_Linear_Algorithms
{
    internal class Task029
    {
        public static void Run()
        {
            //стр. 34/29 зад.

            Console.Write("Въведете знак 1:");
            char ch1 = char.Parse(Console.ReadLine());

            Console.Write("Въведете знак 2:");
            char ch2 = char.Parse(Console.ReadLine());

            Console.WriteLine(ch1>ch2?ch1:ch2);

            Console.ReadKey();
        }
    }
}
