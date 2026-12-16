using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level1
{

    public class Task05_MultiplicationTable : ITask
    {

        public string Title => "Таблица умножения 10×10";

        public string Description => "Выводит ровную таблицу умножения 10×10 с использованием вложенных циклов for.";

        public string[] Requirements => new[]
        {
            "Использовать вложенные циклы for",
            "Выровнять столбцы",
            "Заголовки строк/столбцов — опционально, но приветствуются"
        };

        public string Hint => "Вложенные циклы for (1..10), выравнивание через PadLeft / интерполяцию строк (например, {val,4})";

        public void Run()
        {
            const int size = 10;

            Console.Write("     |");
            for (int col = 1; col <= size; col++)
            {
                Console.Write($"{col,4}");
            }

            Console.WriteLine();
            Console.WriteLine(new string('-', 6 + size * 4));

            for (int row = 1; row <= size; row++)
            {
                Console.Write($"{row,4} |");
                for (int col = 1; col <= size; col++)
                {
                    Console.Write($"{row * col,4}");
                }

                Console.WriteLine();
            }
        }
    }
}