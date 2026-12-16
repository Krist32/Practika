using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level1
{
    public class Task04_EvenOdd : ITask
    {
        public string Title => "Чётность числа (два способа)";

        public string Description => "Определяет, является ли введённое целое число чётным, двумя разными методами.";

        public string[] Requirements => new[]
        {
            "Способ 1: через % 2 == 0",
            "Способ 2: через тернарный оператор ? :",
            "Оба способа реализовать отдельными методами",
            "Вывести результат обоих способов"
        };

        public string Hint => "int.TryParse, оператор остатка %, тернарный оператор ? :";

        public void Run()
        {
            int number = ReadInt("Введите целое число: ");

            bool isEvenByModulo = IsEvenByModulo(number);
            string resultByTernary = CheckEvenByTernary(number);

            Console.WriteLine($"Способ 1 (% 2 == 0): {(isEvenByModulo ? "чётное" : "нечётное")}");
            Console.WriteLine($"Способ 2 (тернарный оператор): {resultByTernary}");
        }

        private static bool IsEvenByModulo(int number)
        {
            return number % 2 == 0;
        }

        private static string CheckEvenByTernary(int number)
        {
            return (number % 2 == 0) ? "чётное" : "нечётное";
        }

        private static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim();

                if (int.TryParse(input, out int value))
                {
                    return value;
                }

                Console.WriteLine("Введите корректное целое число.");
            }
        }
    }
}