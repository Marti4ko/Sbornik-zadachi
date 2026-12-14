using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi._02_Operators
{
    internal class Task007
    {
        public static void Run()
        {
            //стр. 25/7 зад.
            //получаване на стойност true или false за t, въз основа на логически изрази
            bool t;
            int x, y, z, p, q;

            Console.Write("x= ");
            x = int.Parse(Console.ReadLine());

            Console.Write("y= ");
            y = int.Parse(Console.ReadLine());

            Console.Write("z= ");
            z = int.Parse(Console.ReadLine());

            Console.Write("p= ");
            p = int.Parse(Console.ReadLine());

            Console.Write("q= ");
            q = int.Parse(Console.ReadLine());

            //a)
            t = x > 0;
            Console.WriteLine(t);

            //б)
            t = (x == y) && (y == z);
            Console.WriteLine(t);

            //в)
            t = ((x == y && z != x) || (y == z && x != y) || (z == x && z != y));
            //(x == y) != (y == z) || (x == z && x != y) - най-оптималния вид на логическия израз (AI)
            Console.WriteLine(t);

            //г)
            t = p % q == 0;
            Console.WriteLine(t);

            //е)
            int k = 905;
            t = (k % 10 == 5) || ((k / 10) % 10 == 5) || (k / 100 == 5);
            Console.ReadKey(true);
        }
    }
}
