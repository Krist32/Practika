using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level1
{
    public class Task15_PasswordGenerator : ITask
    {
        private const string UpperCaseChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string LowerCaseChars = "abcdefghijklmnopqrstuvwxyz";
        private const string DigitChars = "0123456789";
        private const string SpecialChars = "!@#$%^&*()-_=+[]{}?";
        private const int MinLength = 4;
        private const int MaxLength = 64;

        public string Title => "Генератор паролей";

        public string Description => "Генерирует случайный пароль заданной длины из выбранных категорий символов.";
        public string[] Requirements => new[]
        {
            "Запросить длину пароля (с проверкой корректного диапазона)",
            "Позволить выбрать наборы символов (верхний/нижний регистр, цифры, спецсимволы)",
            "Обработать случай, когда не выбран ни один набор символов",
            "Использовать System.Random и StringBuilder"
        };

        public string Hint => "System.Random, StringBuilder, сборка общего пула символов и выбор по индексу Next(pool.Length)";

        public void Run()
        {
            int length = ReadIntInRange(
                $"Введите длину пароля ({MinLength}..{MaxLength}): ",
                MinLength,
                MaxLength);

            string charPool = BuildCharacterPool();
            if (string.IsNullOrEmpty(charPool))
            {
                Console.WriteLine("Не выбран ни один набор символов. Генерация отменена.");
                return;
            }

            string password = GeneratePassword(length, charPool);
            Console.WriteLine($"Сгенерированный пароль: {password}");
        }

        private static string BuildCharacterPool()
        {
            var pool = new StringBuilder();

            if (AskYesNo("Включить заглавные буквы (A-Z)? (y/n): "))
            {
                pool.Append(UpperCaseChars);
            }

            if (AskYesNo("Включить строчные буквы (a-z)? (y/n): "))
            {
                pool.Append(LowerCaseChars);
            }

            if (AskYesNo("Включить цифры (0-9)? (y/n): "))
            {
                pool.Append(DigitChars);
            }

            if (AskYesNo("Включить спецсимволы (!@#$%^&*...)? (y/n): "))
            {
                pool.Append(SpecialChars);
            }

            return pool.ToString();
        }

        private static string GeneratePassword(int length, string charPool)
        {
            var random = new Random();
            var password = new StringBuilder(length);

            for (int i = 0; i < length; i++)
            {
                int index = random.Next(charPool.Length);
                password.Append(charPool[index]);
            }

            return password.ToString();
        }

        private static bool AskYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();

                if (input == "y" || input == "д" || input == "yes" || input == "да")
                {
                    return true;
                }

                if (input == "n" || input == "н" || input == "no" || input == "нет")
                {
                    return false;
                }

                Console.WriteLine("Введите 'y' (да) или 'n' (нет).");
            }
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
    }
}