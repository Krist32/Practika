using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level1
{
    public class Task12_Factorial : ITask
    {
        private const int MaxSupportedNumber = 20;

        public string Title => "Факториал числа";

        public string Description => "Вычисляет факториал целого неотрицательного числа с проверкой корректности ввода.";

        public string[] Requirements => new[]
        {
            "Принять целое число n (0! = 1)",
            "Для отрицательных чисел вывести сообщение об ошибке",
            "Использовать тип long для хранения результата"
        };

        public string Hint => "Цикл for от 2 до n, тип long, проверка n < 0 и верхнего предела переполнения";

        public void Run()
        {
            int n = ReadInt("Введите целое неотрицательное число (0..20): ");

            if (n < 0)
            {
                Console.WriteLine("Ошибка: факториал определён только для целых неотрицательных чисел.");
                return;
            }

            if (n > MaxSupportedNumber)
            {
                Console.WriteLine($"Ошибка: для типа long поддерживаются значения n не больше {MaxSupportedNumber}.");
                return;
            }

            long factorial = CalculateFactorial(n);
            Console.WriteLine($"{n}! = {factorial}");
        }

        private static long CalculateFactorial(int n)
        {
            long result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }

            return result;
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