using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi
{
    internal class Task02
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

            t = x > 0;
            Console.WriteLine(t);

            t = (x == y) && (y == z);
            Console.WriteLine(t);

            t = ((x == y && z != x) || (y == z && x != y) || (z == x && z != y));
            //(x == y) != (y == z) || (x == z && x != y) - най-оптималния вид на логическия израз (AI)
            Console.WriteLine(t);

            t = p % q == 0;
            Console.WriteLine(t);

            Console.ReadKey(true);
        }        
    }
}
