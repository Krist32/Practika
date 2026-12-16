using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level1
{
    public class Task08_FizzBuzz : ITask
    {
        public string Title => "FizzBuzz 1–100";

        public string Description => "Выводит числа от 1 до 100, заменяя кратные 3 на Fizz, кратные 5 на Buzz, а кратные 15 на FizzBuzz.";

        public string[] Requirements => new[]
        {
            "Пройти по числам от 1 до 100 включительно",
            "Кратным 15 выводить FizzBuzz, кратным 3 — Fizz, кратным 5 — Buzz",
            "Остальным выводить само число",
            "Оформить вывод аккуратно (например, по 10 значений в строке)"
        };

        public string Hint => "Цикл for (1..100), проверка делимости через оператор % (сначала % 15 == 0)";

        public void Run()
        {
            for (int i = 1; i <= 100; i++)
            {
                string output = GetFizzBuzzValue(i);
                Console.Write($"{output,-10}");

                if (i % 10 == 0)
                {
                    Console.WriteLine();
                }
            }
        }

        private static string GetFizzBuzzValue(int number)
        {
            if (number % 15 == 0)
            {
                return "FizzBuzz";
            }

            if (number % 3 == 0)
            {
                return "Fizz";
            }

            if (number % 5 == 0)
            {
                return "Buzz";
            }

            return number.ToString();
        }
    }
}