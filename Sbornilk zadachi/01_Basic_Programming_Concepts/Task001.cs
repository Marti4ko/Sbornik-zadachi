using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi._01_Basic_Programming_Concepts
{
    internal class Task001
    {
        public static void Run()
        {
            //стр. 21/1 зад.
            //Изчислете изразите

            //а)
            int solutionA = -3 + 4 * 2 - 5 / 3;
            Console.WriteLine($"Резултат от израз а): {solutionA}");

            //б)
            int solutionB = 7 % -3 - 2 * 6;
            Console.WriteLine($"Резултат от израз б): {solutionB}");

            //в)
            int solutionC = 7 % 3 - 2 * 6;
            Console.WriteLine($"Резултат от израз в): {solutionC}");

            //г)
            int x = 2, y = 1;
            bool solutionD = (x * y != 0) && (y > x);
            Console.WriteLine($"Резултат от израз г): {solutionD}");

            //д)
            bool solutionF = (x * y != 0) || (y > x);
            Console.WriteLine($"Резултат от израз д): {solutionF}");

            //е)
            bool a = false, b = true;
            bool solutionE = a || !b;
            Console.WriteLine($"Резултат от израз е): {solutionE}");

            Console.ReadKey();
        } 
    }
}
