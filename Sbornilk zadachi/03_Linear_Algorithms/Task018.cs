using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi._03_Linear_Algorithms
{
    internal class Task018
    {
        public static void Run()
        {
            //стр. 31/18 зад.
            //Грешката в израза е, че след точката при 84 веднага има знак за деление

            //Правилен вид на задачата
            Console.WriteLine(Math.Sqrt(84.0 / 5.3));
            Console.ReadKey();
        }
    }
}
