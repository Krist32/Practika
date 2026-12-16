using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level1
{
    public class Task10_LinearSearch : ITask
    {

        public string Title => "Линейный поиск в массиве";

        public string Description => "Ищет заданное целое число в массиве последовательным перебором и выводит все найденные индексы.";

        public string[] Requirements => new[]
        {
            "Использовать линейный поиск (последовательный перебор в цикле), а не Array.IndexOf или LINQ",
            "Вывести все индексы совпадений, если элемент встречается несколько раз",
            "Если элемент не найден — вывести соответствующее сообщение"
        };


        public string Hint => "Цикл for по индексу от 0 до array.Length - 1, List<int> для сбора найденных позиций";

        public void Run()
        {
            int[] numbers = CreateArray();
            int target = ReadInt("Введите число для поиска: ");

            List<int> foundIndices = FindAllIndices(numbers, target);

            Console.WriteLine("\nМассив: " + string.Join(", ", numbers));

            if (foundIndices.Count > 0)
            {
                Console.WriteLine($"Число {target} найдено на индексах: {string.Join(", ", foundIndices)}");
                Console.WriteLine($"Всего совпадений: {foundIndices.Count}");
            }
            else
            {
                Console.WriteLine($"Число {target} в массиве не найдено.");
            }
        }

        private static List<int> FindAllIndices(int[] array, int target)
        {
            var indices = new List<int>();

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == target)
                {
                    indices.Add(i);
                }
            }

            return indices;
        }

        private static int[] CreateArray()
        {
            Console.Write("Выберите режим (1 — сгенерировать случайно, 2 — ввести вручную): ");
            string mode = Console.ReadLine()?.Trim();

            int length = ReadIntInRange("Введите размер массива (от 1 до 50): ", 1, 50);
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
                    array[i] = random.Next(-20, 21);
                }
            }

            return array;
        }

        private static int ReadIntInRange(string prompt, int minValue, int maxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim();

                if (int.TryParse(input, out int value) && value >= minValue && value <= maxValue)
                {
                    return value;
                }

                Console.WriteLine($"Введите целое число от {minValue} до {maxValue}.");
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