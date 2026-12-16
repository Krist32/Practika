using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using PP.Common;

namespace PP.Tasks.Level2
{
    public class Task17_StringBuilderVsConcat : ITask
    {
        private const int Iterations = 50000;

        public string Title => "StringBuilder vs конкатенация (замер)";

        public string Description => "Сравнивает время сборки строки из последовательности чисел оператором '+' и через StringBuilder с помощью Stopwatch.";

        public string[] Requirements => new[]
        {
            "Собрать строку из 10 000 (или 100 000) чисел двумя способами",
            "Замерить время каждого способа через Stopwatch",
            "Вывести оба времени и разницу",
            "Объяснить в комментарии, почему StringBuilder быстрее"
        };
        public string Hint => "System.Diagnostics.Stopwatch, StringBuilder, сравнение ElapsedMilliseconds / ElapsedTicks";

        public void Run()
        {
            Console.WriteLine($"Количество элементов: {Iterations}\n");

            // Способ 1
            // String в .NET иммутабелен при каждой операции += создаётся
            // новый строковый объект в управляемой куче и копируются все предыдущие символы.
            // При N итерациях это приводит к O(N^2) копирований и лишней нагрузке на GC.
            var concatWatch = Stopwatch.StartNew();
            string concatenated = BuildWithConcat(Iterations);
            concatWatch.Stop();

            // Способ 2: StringBuilder.
            // StringBuilder использует внутренний изменяемый буфер символов (char[]) и удваивает
            // его ёмкость при нехватке места, что даёт амортизированную линейную сложность O(N)
            // и минимум аллокаций.
            var builderWatch = Stopwatch.StartNew();
            string built = BuildWithStringBuilder(Iterations);
            builderWatch.Stop();

            bool areEqual = concatenated == built;
            double concatMs = concatWatch.Elapsed.TotalMilliseconds;
            double builderMs = builderWatch.Elapsed.TotalMilliseconds;
            double diffMs = concatMs - builderMs;

            Console.WriteLine($"Конкатенация ('+'): {concatMs:F3} мс ({concatWatch.ElapsedTicks} тиков)");
            Console.WriteLine($"StringBuilder:      {builderMs:F3} мс ({builderWatch.ElapsedTicks} тиков)");
            Console.WriteLine($"Разница:            {diffMs:F3} мс");
            Console.WriteLine($"Строки совпадают:   {areEqual} (длина: {built.Length} символов)");

            if (builderMs > 0)
            {
                Console.WriteLine($"StringBuilder быстрее примерно в {concatMs / builderMs:F1} раз.");
            }
        }

        private static string BuildWithConcat(int count)
        {
            string result = string.Empty;
            for (int i = 0; i < count; i++)
            {
                result += i + ",";
            }

            return result;
        }

        private static string BuildWithStringBuilder(int count)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < count; i++)
            {
                sb.Append(i).Append(',');
            }

            return sb.ToString();
        }
    }
}