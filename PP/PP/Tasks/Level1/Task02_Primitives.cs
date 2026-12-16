using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using PP.Common;

namespace PP.Tasks.Level1
{
    public class Task02_Primitives : ITask
    {
        public string Title => "Переменные примитивных типов";

        public string Description => "Объявляет переменные базовых типов и выводит их значения и имена типов.";

        public string[] Requirements => new[]
        {
            "Объявить минимум: int, long, double, float, decimal, bool, char, string",
            "Для каждой переменной вывести значение и GetType().Name",
            "decimal — с суффиксом m, float — с f",
            "Вывести строки в формате «имя = значение (тип)»"
        };

        public string Hint => "Суффиксы литералов: f (float), m (decimal); метод object.GetType().Name";

        public void Run()
        {
            int intValue = 42;
            long longValue = 9_000_000_000L;
            double doubleValue = 3.14159;
            float floatValue = 2.5f;
            decimal decimalValue = 199.99m;
            bool boolValue = true;
            char charValue = 'A';
            string stringValue = "C#";

            PrintVariable("intValue", intValue);
            PrintVariable("longValue", longValue);
            PrintVariable("doubleValue", doubleValue);
            PrintVariable("floatValue", floatValue);
            PrintVariable("decimalValue", decimalValue);
            PrintVariable("boolValue", boolValue);
            PrintVariable("charValue", charValue);
            PrintVariable("stringValue", stringValue);
        }

        private static void PrintVariable(string name, object value)
        {
            string formattedValue = value is IFormattable formattable
                ? formattable.ToString(null, CultureInfo.InvariantCulture)
                : value.ToString();

            Console.WriteLine($"{name} = {formattedValue} ({value.GetType().Name})");
        }
    }
}
