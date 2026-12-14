using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi._03_Linear_Algorithms
{
    internal class Task012
    {
        public static void Run()
        {
            //стр. 30/12 зад.
            //Изведете 4-та цифра на седем цифрено число
            string input = Console.ReadLine();
            Console.WriteLine(input[3]); //3, защото индексацията започва от 0!!!
            Console.ReadKey();
        }
    }
}
