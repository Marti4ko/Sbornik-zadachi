using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi._03_Linear_Algorithms
{
    internal class Task022
    {
        public static void Run()
        {
            //стр. 33/22 зад.
            int n = 1; double x = 2.0;
            x %= n;
            Console.WriteLine(x);
            //n = Math.Sqrt(n); <-- Не може
            Console.ReadKey();
        }
    }
}
