using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level1
{
    public class Task13_Palindrome : ITask
    {
        public string Title => "Проверка строки на палиндром";

        public string Description => "Проверяет, является ли введённая строка палиндромом, игнорируя регистр, пробелы и знаки препинания.";

        public string[] Requirements => new[]
        {
            "Игнорировать регистр букв",
            "Игнорировать пробелы и знаки препинания",
            "Вывести понятный результат проверки"
        };

        public string Hint => "char.IsLetterOrDigit, char.ToLowerInvariant, сравнение символов с двух концов (два указателя)";

        public void Run()
        {
            Console.Write("Введите строку: ");
            string input = Console.ReadLine() ?? string.Empty;

            string normalized = NormalizeLettersAndDigits(input);
            bool isPalindrome = IsPalindrome(normalized);

            Console.WriteLine($"Очищенная строка: \"{normalized}\"");
            Console.WriteLine(isPalindrome
                ? "Результат: строка является палиндромом."
                : "Результат: строка НЕ является палиндромом.");
        }

        private static string NormalizeLettersAndDigits(string text)
        {
            var sb = new StringBuilder(text.Length);

            foreach (char ch in text)
            {
                if (char.IsLetterOrDigit(ch))
                {
                    sb.Append(char.ToLowerInvariant(ch));
                }
            }

            return sb.ToString();
        }

        private static bool IsPalindrome(string normalizedText)
        {
            int left = 0;
            int right = normalizedText.Length - 1;

            while (left < right)
            {
                if (normalizedText[left] != normalizedText[right])
                {
                    return false;
                }

                left++;
                right--;
            }

            return true;
        }
    }
}