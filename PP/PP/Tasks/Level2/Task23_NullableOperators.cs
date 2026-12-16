using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level2
{
    public class ProfileInfo
    {
        public string DisplayName { get; set; }
    }
    public class Task23_NullableOperators : ITask
    {
        private readonly System.Collections.Generic.Dictionary<string, int> _scores =
            new System.Collections.Generic.Dictionary<string, int>
            {
                { "alice", 95 },
                { "bob", 80 },
                { "charlie", 0 }
            };

        public string Title => "Nullable-типы, ??, ?.";

        public string Description => "Демонстрирует возврат int? с null, проверку HasValue/Value, оператор ?? для значения по умолчанию и ?. для безопасного доступа.";

        public string[] Requirements => new[]
        {
            "Метод int? FindValue(string key) — возвращает null, если ключа нет",
            "Использовать ?? для значения по умолчанию",
            "Использовать ?. для безопасного доступа к свойству объекта, который может быть null",
            "Использовать HasValue / Value с проверкой",
            "Продемонстрировать на найденном и ненайденном ключом"
        };

        public string Hint => "int? (Nullable<int>), HasValue + Value, оператор ??, оператор ?.";

        public void Run()
        {
            DemonstrateKey("alice");
            System.Console.WriteLine();
            DemonstrateKey("unknown_user");
            System.Console.WriteLine();
            DemonstrateNullConditional();
        }

        public int? FindValue(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return null;
            }

            if (_scores.TryGetValue(key, out int value))
            {
                return value;
            }

            return null;
        }

        private void DemonstrateKey(string key)
        {
            int? found = FindValue(key);

            if (found.HasValue)
            {
                System.Console.WriteLine($"Ключ \"{key}\": HasValue = true, Value = {found.Value}");
            }
            else
            {
                System.Console.WriteLine($"Ключ \"{key}\": HasValue = false (вернулся null)");
            }

            int finalScore = found ?? -1;
            System.Console.WriteLine($"С оператором ?? (по умолчанию -1): {finalScore}");
        }

        private static void DemonstrateNullConditional()
        {
            ProfileInfo existingProfile = new ProfileInfo { DisplayName = "Kirill" };
            ProfileInfo missingProfile = null;

            string name1 = existingProfile?.DisplayName ?? "Гость";
            string name2 = missingProfile?.DisplayName ?? "Гость";

            System.Console.WriteLine($"Существующий профиль (?. и ??): {name1}");
            System.Console.WriteLine($"Пустой профиль (?. и ??):      {name2}");
        }
    }
}