using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level2
{
    public class Task18_TryParseVsTryCatch : ITask
    {

        public string Title => "TryParse vs try/catch";

        public string Description => "Сравнивает разбор целого числа через int.TryParse и через int.Parse внутри try/catch на корректных и некорректных данных.";

        public string[] Requirements => new[]
        {
            "Способ 1: int.TryParse — вернуть bool + значение через out",
            "Способ 2: int.Parse внутри try/catch — ловить FormatException",
            "Оба оформить отдельными методами",
            "Продемонстрировать на корректном (\"123\") и некорректном (\"abc\") вводе"
        };

        public string Hint => "int.TryParse(s, out int result), блок try { int.Parse(s); } catch (FormatException)";

        public void Run()
        {
            string[] testInputs = { "123", "abc", "-45", "999999999999999" };

            Console.WriteLine("Демонстрация на тестовых строках:\n");
            foreach (string sample in testInputs)
            {
                TestBothMethods(sample);
            }

            Console.Write("Введите свою строку для проверки (или Enter для пропуска): ");
            string userInput = Console.ReadLine();
            if (!string.IsNullOrEmpty(userInput))
            {
                Console.WriteLine();
                TestBothMethods(userInput);
            }
        }

        private static void TestBothMethods(string input)
        {
            Console.WriteLine($"Входная строка: \"{input}\"");

            bool ok1 = TryParseWithTryParse(input, out int value1);
            Console.WriteLine(ok1
                ? $"  [TryParse]  Успех: число = {value1}"
                : $"  [TryParse]  Ошибка разбора: значение по умолчанию = {value1}");

            bool ok2 = TryParseWithTryCatch(input, out int value2);
            Console.WriteLine(ok2
                ? $"  [try/catch] Успех: число = {value2}"
                : $"  [try/catch] Ошибка разбора: значение по умолчанию = {value2}");

            Console.WriteLine();
        }

        private static bool TryParseWithTryParse(string input, out int result)
        {
            return int.TryParse(input, out result);
        }

        private static bool TryParseWithTryCatch(string input, out int result)
        {
            try
            {
                result = int.Parse(input);
                return true;
            }
            catch (FormatException)
            {
                result = 0;
                return false;
            }
            catch (OverflowException)
            {
                result = 0;
                return false;
            }
        }
    }
}