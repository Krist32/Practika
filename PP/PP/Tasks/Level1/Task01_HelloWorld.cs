using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using PP.Common;

namespace PP.Tasks.Level1
{
    public class Task01_HelloWorld : ITask
    {
        public string Title => "Hello, World + текущая дата";

        public string Description => "Выводит приветствие и текущую дату в формате дд.мм.гггг.";

        public string[] Requirements => new[]
        {
            "Использовать Console.WriteLine",
            "Дату получить через DateTime.Now, отформатировать как dd.MM.yyyy",
            "Вывести две строки: приветствие и дату"
        };

        public string Hint => "System.DateTime.Now.ToString(\"dd.MM.yyyy\", CultureInfo.InvariantCulture), System.Console.WriteLine";

        public void Run()
        {
            string greeting = "Привет, мир!";
            string currentDate = DateTime.Now.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);

            Console.WriteLine(greeting);
            Console.WriteLine(currentDate);
        }
    }
}
