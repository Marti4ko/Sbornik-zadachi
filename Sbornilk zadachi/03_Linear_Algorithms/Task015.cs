using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi._03_Linear_Algorithms
{
    internal class Task015
    {
        public static void Run()
        {
            //стр. 30/15 зад.
            /* Намерете разстоянието между точки А и В с дадени координати
             Към задачата има чертеж относно формулата. Файлът се намира в папка
             Sketches в папката на този раздел, чертежът е с име Sketch01.png */
            Console.WriteLine("Въведете координати на т. А");
            Console.Write("xA = ");
            double xA = double.Parse(Console.ReadLine());
            Console.Write("yA = ");
            double yA = double.Parse(Console.ReadLine());

            Console.WriteLine("Въведете координати на т. B");
            Console.Write("xA = ");
            double xB = double.Parse(Console.ReadLine());
            Console.Write("yA = ");
            double yB = double.Parse(Console.ReadLine());

            double d = Math.Sqrt(Math.Pow((xA - xB), 2) + Math.Pow((yA - yB), 2));

            Console.WriteLine($"Разликата е: {d}");
            Console.ReadKey();
        }
    }
}
