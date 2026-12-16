using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level1
{
    public class Task14_Fibonacci : ITask
    {
        private const int MaxCount = 50;

        public string Title => "Числа Фибоначчи";

        public string Description => "Выводит первые N чисел последовательности Фибоначчи (начиная с 0, 1).";

        public string[] Requirements => new[]
        {
            "Принять количество элементов N (целое число от 1 до 50)",
            "Последовательность начинается с 0, 1, далее каждое число равно сумме двух предыдущих",
            "Корректно обработать N = 1 и N = 2, а также неверный ввод",
            "Использовать тип long"
        };

        public string Hint => "Переменные prev = 0 и curr = 1, цикл for, тип long";

        public void Run()
        {
            int count = ReadCount("Введите количество чисел Фибоначчи (1..50): ");
            long[] sequence = GenerateFibonacci(count);

            Console.WriteLine($"Первые {count} чисел Фибоначчи:");
            Console.WriteLine(string.Join(", ", sequence));
        }

        private static long[] GenerateFibonacci(int count)
        {
            long[] result = new long[count];

            if (count >= 1)
            {
                result[0] = 0;
            }

            if (count >= 2)
            {
                result[1] = 1;
            }

            for (int i = 2; i < count; i++)
            {
                result[i] = result[i - 1] + result[i - 2];
            }

            return result;
        }

        private static int ReadCount(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim();

                if (int.TryParse(input, out int value) && value >= 1 && value <= MaxCount)
                {
                    return value;
                }

                Console.WriteLine($"Введите целое число от 1 до {MaxCount}.");
            }
        }
    }
}