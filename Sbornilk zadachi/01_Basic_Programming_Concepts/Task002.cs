using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi._01_Basic_Programming_Concepts
{
    internal class Task002
    {
        public static void Run()
        {
            //стр. 21/2 зад.
            //Запишете израз, който е истина при даденото условие и лъжа при противното.

            //а)
            bool a =true, b= false;
            bool solutionA = a || b;
            Console.WriteLine($"Резултат от израз а): {solutionA}");

            //б)
            bool c = true, d = true;
            bool solutionB = c && d;
            Console.WriteLine($"Резултат от израз б): {solutionB}");

            //в)
            double x = 0.5;
            bool solutionC = 0 < x && x < 1;
            Console.WriteLine($"Резултат от израз в): {solutionC}");

            //г)
            double y=0.1, z=0.2;
            bool solutionD = x == (x > (y > z ? y : z) ? x : y > z ? y : z);
            Console.WriteLine($"Резултат от израз г): {solutionD}");

            //д)
            x = 0.15;
            bool solutionE = x != (x > (y > z ? y : z) ? x : y > z ? y : z);
            Console.WriteLine($"Резултат от израз д): {solutionE}");
        }
    }
}
