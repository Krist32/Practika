using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level1
{

    public class Task06_DigitSum : ITask
    {
        public string Title => "Сумма цифр числа (строка + арифметика)";

        public string Description => "Находит сумму цифр целого числа двумя способами с учётом отрицательных значений.";

        public string[] Requirements => new[]
        {
            "Способ 1 (строка): число -> ToString() -> по символам -> int.Parse каждой цифры",
            "Способ 2 (арифметика): цикл while (n > 0) { sum += n % 10; n /= 10; }",
            "Оба способа оформить отдельными методами",
            "Отрицательные числа — брать модуль"
        };

        public string Hint => "Math.Abs, ToString(), char.ToString() / int.Parse, цикл while с % 10 и / 10";


        public void Run()
        {
            long number = ReadLong("Введите целое число: ");

            int sumByString = SumDigitsByString(number);
            int sumByArithmetic = SumDigitsByArithmetic(number);

            Console.WriteLine($"Способ 1 (строка): {sumByString}");
            Console.WriteLine($"Способ 2 (арифметика): {sumByArithmetic}");
        }

        private static int SumDigitsByString(long number)
        {
            string digitsText = Math.Abs(number).ToString();
            int sum = 0;

            for (int i = 0; i < digitsText.Length; i++)
            {
                sum += int.Parse(digitsText[i].ToString());
            }

            return sum;
        }

        private static int SumDigitsByArithmetic(long number)
        {
            long n = Math.Abs(number);
            int sum = 0;

            while (n > 0)
            {
                sum += (int)(n % 10);
                n /= 10;
            }

            return sum;
        }

        private static long ReadLong(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim();

                if (long.TryParse(input, out long value))
                {
                    return value;
                }

                Console.WriteLine("Введите корректное целое число.");
            }
        }
    }
}