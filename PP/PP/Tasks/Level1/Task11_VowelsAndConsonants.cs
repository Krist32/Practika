using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level1
{
    public class Task11_VowelsAndConsonants : ITask
    {
        private static readonly HashSet<char> Vowels = new HashSet<char>
        {
            'a', 'e', 'i', 'o', 'u', 'y',
            'а', 'е', 'ё', 'и', 'о', 'у', 'ы', 'э', 'ю', 'я'
        };

        public string Title => "Подсчёт гласных и согласных в строке";

        public string Description => "Подсчитывает количество гласных и согласных букв в введённой строке без учёта регистра и знаков препинания.";

        public string[] Requirements => new[]
        {
            "Учитывать оба регистра букв",
            "Игнорировать цифры, пробелы, знаки препинания и прочие небуквенные символы",
            "Вывести количество гласных и согласных"
        };

        public string Hint => "char.IsLetter, char.ToLowerInvariant, HashSet<char> с набором гласных букв";

        public void Run()
        {
            Console.Write("Введите строку: ");
            string input = Console.ReadLine() ?? string.Empty;

            CountLetters(input, out int vowelsCount, out int consonantsCount);

            Console.WriteLine($"Гласных букв: {vowelsCount}");
            Console.WriteLine($"Согласных букв: {consonantsCount}");
        }

        private static void CountLetters(string text, out int vowelsCount, out int consonantsCount)
        {
            vowelsCount = 0;
            consonantsCount = 0;

            foreach (char ch in text)
            {
                if (!char.IsLetter(ch))
                {
                    continue;
                }

                char lower = char.ToLowerInvariant(ch);
                if (Vowels.Contains(lower))
                {
                    vowelsCount++;
                }
                else
                {
                    consonantsCount++;
                }
            }
        }
    }
}