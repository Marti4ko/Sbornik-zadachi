using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sbornik_zadachi._03_Linear_Algorithms
{
    internal class Task011
    {
        public static void Run()
        {
            //стр. 30/11 зад.
            //Да се въведе трицифрено число и да се изведат отделно стот., дес. и ед.
            Console.Write("Въведете число: ");
            string input = Console.ReadLine();
            while (input.Length == 0 || input == null)
            {
                Console.Write("Въведете число: ");
                input = Console.ReadLine();
            }
            int temp = input[0];
            if (input[0] == '-')
            {
                int num = int.Parse(input);
                num *= -1;
                input = num.ToString();
            }
            string[] fragsOfNum = { "Единици", "Десетици", "Стотици", "Хиляди", "Десетохиляди", "Стохиляди" };

            for (int i = input.Length - 1; i >= 0; i--)
            {
                Console.WriteLine($"{fragsOfNum[i]}: {input[input.Length - (i + 1)]}");
            }
            Console.ReadKey();
        }
    }
}
