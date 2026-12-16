using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level2
{
    public class Task22_ParamsAndOverload : ITask
    {
        public string Title => "params-метод + перегрузка";

        public string Description => "Реализует метод суммы с params и перегрузку для массива int[], проверяя вызов с аргументами, массивом и без аргументов.";

        public string[] Requirements => new[]
        {
            "Метод Sum(params int[] numbers) — сумма произвольного числа чисел",
            "Перегрузка Sum(int[] numbers) — та же логика для массива",
            "Продемонстрировать Sum(1, 2, 3), Sum(new[] { 1, 2, 3 }), Sum()",
            "Пустой вызов должен вернуть 0"
        };

        public string Hint => "Модификатор params для переменного числа аргументов, проверка на null и пустой массив";

        public void Run()
        {
            int fromParams = Sum(1, 2, 3);
            int fromArray = Sum(new[] { 1, 2, 3 });
            int fromEmpty = Sum();
            int fromOverload = Sum(new[] { 1, 2, 3 }, 10);
            int fromMany = Sum(10, -4, 7, 25, -8);

            System.Console.WriteLine($"Sum(1, 2, 3)               = {fromParams}");
            System.Console.WriteLine($"Sum(new[] {{ 1, 2, 3 }})    = {fromArray}");
            System.Console.WriteLine($"Sum()                      = {fromEmpty}");
            System.Console.WriteLine($"Sum(new[] {{ 1, 2, 3 }}, 10) = {fromOverload}");
            System.Console.WriteLine($"Sum(10, -4, 7, 25, -8)     = {fromMany}");
        }

        public static int Sum(params int[] numbers)
        {
            return SumArray(numbers);
        }

        public static int Sum(int[] numbers, int multiplier)
        {
            return SumArray(numbers) * multiplier;
        }

        private static int SumArray(int[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
            {
                return 0;
            }

            int total = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                total += numbers[i];
            }

            return total;
        }
    }
}