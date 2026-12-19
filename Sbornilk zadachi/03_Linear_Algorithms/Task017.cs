using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi._03_Linear_Algorithms
{
    internal class Task017
    {
        public static void Run()
        {
            //стр. 30/17 зад.
            /*Следният фрагмент показва кода на въведения символ в ASCII таблицата*/
            char ch = char.Parse(Console.ReadLine());
            Console.WriteLine($"{ch} --> {(int)ch}");
            Console.ReadKey();
        }
    }
}
