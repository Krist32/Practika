using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using PP.Common;

namespace PP.Tasks.Level2
{

    public class Task34_LinqGroupWordsByFirstLetter : ITask
    {
        public string Title => "LINQ: группировка слов по первой букве";

        public string Description => "Группирует список слов по первой букве с помощью LINQ, сортирует группы и слова внутри каждой группы.";

        public string[] Requirements => new[]
        {
            "Взять список слов (10+)",
            "Сгруппировать через LINQ GroupBy по первой букве",
            "Отсортировать группы по первой букве",
            "Внутри группы — отсортировать слова",
            "Вывести «Буква: слово1, слово2, ...»"
        };

        public string Hint => "GroupBy, OrderBy по ключу группы и OrderBy внутри каждой группы, затем объединение через System.String.Join";

        public void Run()
        {
            var words = new System.Collections.Generic.List<string>
            {
                "делегат",
                "асинхронность",
                "событие",
                "алгоритм",
                "компилятор",
                "структура",
                "дескриптор",
                "абстракция",
                "сборка",
                "итератор",
                "контракт",
                "интерфейс",
                "исключение"
            };

            var groupedWords = words
                .Where(w => !string.IsNullOrWhiteSpace(w))
                .Select(w => w.Trim())
                .GroupBy(w => char.ToLowerInvariant(w[0]))
                .OrderBy(g => g.Key)
                .Select(g => new
                {
                    Letter = g.Key,
                    SortedWords = g.OrderBy(w => w, System.StringComparer.CurrentCultureIgnoreCase).ToList()
                });

            foreach (var group in groupedWords)
            {
                string line = $"{group.Letter}: {string.Join(", ", group.SortedWords)}";
                System.Console.WriteLine(line);
            }
        }
    }
}