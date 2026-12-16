using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level2
{
    public enum WorkDayOfWeek
    {
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
        Sunday
    }
    public class Task21_DaysOfWeekEnum : ITask
    {
        public string Title => "enum дни недели";

        public string Description => "Описывает дни недели через enum, определяет выходной день и возвращает русское название для каждого дня.";

        public string[] Requirements => new[]
        {
            "Перечисление дней недели от Monday до Sunday",
            "Метод IsWeekend — true для субботы и воскресенья",
            "Метод GetRussianName — название дня на русском",
            "Вывод информации по всем 7 дням"
        };

        public string Hint => "enum, switch по значению перечисления, перебор всех значений через System.Enum.GetValues";

        public void Run()
        {
            System.Array days = System.Enum.GetValues(typeof(WorkDayOfWeek));

            foreach (WorkDayOfWeek day in days)
            {
                string russianName = GetRussianName(day);
                bool weekend = IsWeekend(day);
                string dayType = weekend ? "выходной" : "будний";

                System.Console.WriteLine($"{day,-10} | {russianName,-11} | {dayType}");
            }
        }

        public static bool IsWeekend(WorkDayOfWeek day)
        {
            return day == WorkDayOfWeek.Saturday || day == WorkDayOfWeek.Sunday;
        }

        public static string GetRussianName(WorkDayOfWeek day)
        {
            switch (day)
            {
                case WorkDayOfWeek.Monday:
                    return "Понедельник";
                case WorkDayOfWeek.Tuesday:
                    return "Вторник";
                case WorkDayOfWeek.Wednesday:
                    return "Среда";
                case WorkDayOfWeek.Thursday:
                    return "Четверг";
                case WorkDayOfWeek.Friday:
                    return "Пятница";
                case WorkDayOfWeek.Saturday:
                    return "Суббота";
                case WorkDayOfWeek.Sunday:
                    return "Воскресенье";
                default:
                    return "Неизвестный день";
            }
        }
    }
}