using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi._03_Linear_Algorithms
{
    internal class Task013
    {
        public static void Run()
        {
            //стр. 30/13 зад.
            //Изведете k-та цифра на седем цифрено число
            string input = Console.ReadLine();
            int index = int.Parse(Console.ReadLine());
            Console.WriteLine(input[index - 1]);
            Console.ReadKey();
        }
    }
}
