using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level2
{
    public static class StringExtensions
    {
        public static string ReverseString(this string source)
        {
            if (string.IsNullOrEmpty(source) || source.Length == 1)
            {
                return source ?? string.Empty;
            }

            var sb = new StringBuilder(source.Length);
            for (int i = source.Length - 1; i >= 0; i--)
            {
                sb.Append(source[i]);
            }

            return sb.ToString();
        }

        public static int WordCount(this string source)
        {
            if (string.IsNullOrWhiteSpace(source))
            {
                return 0;
            }

            string[] words = source.Split(
                new[] { ' ', '\t', '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries);

            return words.Length;
        }

        public static bool IsPalindrome(this string source)
        {
            if (string.IsNullOrEmpty(source))
            {
                return false;
            }

            var cleaned = new StringBuilder(source.Length);
            foreach (char ch in source)
            {
                if (char.IsLetterOrDigit(ch))
                {
                    cleaned.Append(char.ToLowerInvariant(ch));
                }
            }

            if (cleaned.Length == 0)
            {
                return false;
            }

            int left = 0;
            int right = cleaned.Length - 1;
            while (left < right)
            {
                if (cleaned[left] != cleaned[right])
                {
                    return false;
                }

                left++;
                right--;
            }

            return true;
        }
    }

    public class Task16_StringExtensions : ITask
    {
        public string Title => "Методы расширения для string";

        public string Description => "Демонстрирует extension-методы IsPalindrome(), WordCount() и ReverseString() для строки.";

        public string[] Requirements => new[]
        {
            "Статический класс StringExtensions",
            "Методы IsPalindrome(), WordCount(), ReverseString() с первым параметром this string",
            "Продемонстрировать вызов на 2-3 строках (например, \"abc\".ReverseString())"
        };

        public string Hint => "public static class, первый параметр this string, вызов как у метода экземпляра";

        public void Run()
        {
            string[] samples =
            {
                "abc",
                "А роза упала на лапу Азора",
                "  C# практикум   уровень   два  "
            };

            Console.WriteLine($"Прямой вызов \"abc\".ReverseString() => \"{"abc".ReverseString()}\"");
            Console.WriteLine();

            foreach (string sample in samples)
            {
                Console.WriteLine($"Строка: \"{sample}\"");
                Console.WriteLine($"  ReverseString(): \"{sample.ReverseString()}\"");
                Console.WriteLine($"  WordCount():     {sample.WordCount()}");
                Console.WriteLine($"  IsPalindrome():  {sample.IsPalindrome()}");
            }
        }
    }
}