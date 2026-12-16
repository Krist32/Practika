using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level1
{
    public class Task09_ArrayMinMax : ITask
    {
        public string Title => "Поиск минимума и максимума в массиве";

        public string Description => "Формирует массив целых чисел и находит минимальный и максимальный элементы проходом по массиву.";

        public string[] Requirements => new[]
        {
            "Не использовать методы Min() и Max() из LINQ",
            "Инициализировать min и max первым элементом массива",
            "Вывести массив, минимум и максимум"
        };

        public string Hint => "Массив int[], цикл for с i = 1, System.Random или ввод элементов с клавиатуры";

        public void Run()
        {
            int[] numbers = CreateArray();

            if (numbers.Length == 0)
            {
                Console.WriteLine("Массив пуст.");
                return;
            }

            int min = numbers[0];
            int max = numbers[0];

            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] < min)
                {
                    min = numbers[i];
                }

                if (numbers[i] > max)
                {
                    max = numbers[i];
                }
            }

            Console.WriteLine("Массив: " + string.Join(", ", numbers));
            Console.WriteLine($"Минимум: {min}");
            Console.WriteLine($"Максимум: {max}");
        }

        private static int[] CreateArray()
        {
            Console.Write("Выберите режим (1 — сгенерировать случайно, 2 — ввести вручную): ");
            string mode = Console.ReadLine()?.Trim();

            int length = ReadPositiveInt("Введите размер массива (от 1 до 50): ", 1, 50);
            int[] array = new int[length];

            if (mode == "2")
            {
                for (int i = 0; i < length; i++)
                {
                    array[i] = ReadInt($"Элемент [{i}]: ");
                }
            }
            else
            {
                var random = new Random();
                for (int i = 0; i < length; i++)
                {
                    array[i] = random.Next(-100, 101);
                }
            }

            return array;
        }

        private static int ReadPositiveInt(string prompt, int minValue, int maxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim();

                if (int.TryParse(input, out int value) && value >= minValue && value <= maxValue)
                {
                    return value;
                }

                Console.WriteLine($"Введите целое число в диапазоне от {minValue} до {maxValue}.");
            }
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