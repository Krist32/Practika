using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level2
{
    public class Task20_GenericsSwapAndMax : ITask
    {
        public string Title => "Обобщения: Swap<T>, Max<T> с IComparable<T>";

        public string Description => "Демонстрирует обобщённый обмен значений Swap<T> и поиск максимума Max<T> с ограничением IComparable<T> для разных типов.";

        public string[] Requirements => new[]
        {
            "Метод Swap<T>(ref T a, ref T b) без ограничений на T",
            "Метод Max<T>(T a, T b) where T : IComparable<T> с ограничением",
            "Продемонстрировать на int, string, double"
        };

        public string Hint => "Ключевое слово ref для Swap, вызов a.CompareTo(b) > 0 для Max";

        public void Run()
        {
            DemonstrateForType(15, 42, "int");
            System.Console.WriteLine();

            DemonstrateForType("alpha", "omega", "string");
            System.Console.WriteLine();

            DemonstrateForType(3.14, 2.71, "double");
        }

        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

        public static T Max<T>(T a, T b) where T : System.IComparable<T>
        {
            if (a == null)
            {
                return b;
            }

            if (b == null)
            {
                return a;
            }

            return a.CompareTo(b) >= 0 ? a : b;
        }

        private static void DemonstrateForType<T>(T first, T second, string typeName) where T : System.IComparable<T>
        {
            T maxValue = Max(first, second);
            System.Console.WriteLine($"[{typeName}] Исходные значения: a = {first}, b = {second}");
            System.Console.WriteLine($"[{typeName}] Max(a, b) = {maxValue}");

            Swap(ref first, ref second);
            System.Console.WriteLine($"[{typeName}] После Swap(ref a, ref b): a = {first}, b = {second}");
        }
    }
}