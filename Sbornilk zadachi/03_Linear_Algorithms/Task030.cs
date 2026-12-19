using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi._03_Linear_Algorithms
{
    internal class Task030
    {
        public static void Run()
        {
            Console.Write("Въведете буква: ");
            char ch = char.Parse(Console.ReadLine());

            //С използване на готови методи
            //string letter = ch.ToString().ToUpper();
            //Console.WriteLine($"Главната буква е: {letter}");

            //Със собствен метод
            char c = (char)(ch - 'a' + 'A');
            Console.WriteLine($"Главната буква е: {c}");
            Console.ReadKey();
        }
    }
}
