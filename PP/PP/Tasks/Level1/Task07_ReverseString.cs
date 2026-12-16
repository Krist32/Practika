using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level1
{
    public class Task07_ReverseString : ITask
    {

        public string Title => "Реверс строки без LINQ";

        public string Description => "Переворачивает введённую строку вручную без использования LINQ и Array.Reverse.";

        public string[] Requirements => new[]
        {
            "Не использовать Array.Reverse и LINQ",
            "Реализовать через цикл for от конца к началу (или через char[] и swap)",
            "Пустая строка и строка из одного символа — обрабатываются корректно"
        };

        public string Hint => "Цикл for от input.Length - 1 до 0, StringBuilder или char[]";

        public void Run()
        {
            Console.Write("Введите строку: ");
            string input = Console.ReadLine() ?? string.Empty;

            string reversed = ReverseWithoutLinq(input);

            Console.WriteLine($"Исходная строка: \"{input}\"");
            Console.WriteLine($"Перевёрнутая строка: \"{reversed}\"");
        }

        private static string ReverseWithoutLinq(string text)
        {
            if (string.IsNullOrEmpty(text) || text.Length == 1)
            {
                return text ?? string.Empty;
            }

            var result = new StringBuilder(text.Length);
            for (int i = text.Length - 1; i >= 0; i--)
            {
                result.Append(text[i]);
            }

            return result.ToString();
        }
    }
}