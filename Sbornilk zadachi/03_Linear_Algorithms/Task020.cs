using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi._03_Linear_Algorithms
{
    internal class Task020
    {
        public static void Run()
        {
            //стр. 32/20 зад.
            //Какво ще изведете програмата
            int x = 2, y = 2, z = 2;
            x += y += z;
            Console.WriteLine(x > y ? x : y);
            Console.ReadKey();
        }
    }
}
