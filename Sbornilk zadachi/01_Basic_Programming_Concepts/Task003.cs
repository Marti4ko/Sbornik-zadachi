using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi._01_Basic_Programming_Concepts
{
    internal class Task003
    {
        public static void Run()
        {
            //стр. 22/3 зад.
            //Докажете тъждествата
            /* Тази задача не набляга на програмиране толкова, а по-скоро на логиката
               целта е да се упражни разбирането на логическите операции, когато
               се прилагат в различни комбинации */
            bool a = true;

            //а) 
            Console.WriteLine($"a) = {a && !a}");

            //а) 
            Console.WriteLine($"б) = {a || !a}");

            //а) 
            Console.WriteLine($"в) = {!(!a) == a}");

            //а) 
            Console.WriteLine($"г) = {(true || a) == a}");

            //а) 
            Console.WriteLine($"д) = {(false && a) == false}");

            //а) 
            Console.WriteLine($"е) = {(a || a) == a}");
        }
    }
}
