using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level2
{
    public class Temperature
    {
        public const double AbsoluteZeroCelsius = -273.15;

        private double _celsius;

        public Temperature(double celsius = 0.0)
        {
            Celsius = celsius;
        }

        public double Celsius
        {
            get { return _celsius; }
            set
            {
                if (value < AbsoluteZeroCelsius)
                {
                    throw new System.ArgumentOutOfRangeException(
                        nameof(value),
                        value,
                        $"Температура не может быть ниже абсолютного нуля ({AbsoluteZeroCelsius:F2} °C).");
                }

                _celsius = value;
            }
        }

        public double Fahrenheit
        {
            get { return (_celsius * 9.0 / 5.0) + 32.0; }
        }

        public override string ToString()
        {
            return $"{Celsius:F2} °C ({Fahrenheit:F2} °F)";
        }
    }

    public class Task32_TemperatureValidation : ITask
    {
        public string Title => "Свойства с валидацией (Temperature)";

        public string Description => "Реализует класс Temperature с проверкой нижнего порога -273.15 °C в сеттере Celsius и вычисляемым свойством Fahrenheit.";

        public string[] Requirements => new[]
        {
            "Свойство Celsius с проверкой в set: не ниже -273.15",
            "При некорректном значении — бросать ArgumentOutOfRangeException",
            "Вычисляемое свойство Fahrenheit (только get)",
            "Продемонстрировать корректное и некорректное присваивание"
        };

        public string Hint => "Приватное поле _celsius, проверка value < -273.15 в set и формула (Celsius * 9.0 / 5.0) + 32.0 в get Fahrenheit";

        public void Run()
        {
            var temp = new Temperature(20.0);
            System.Console.WriteLine($"Начальная температура: {temp}");

            temp.Celsius = -273.15;
            System.Console.WriteLine($"Граничное значение (абсолютный ноль): {temp}");

            temp.Celsius = 36.6;
            System.Console.WriteLine($"Корректное значение: {temp.Celsius:F2} °C -> {temp.Fahrenheit:F2} °F");

            try
            {
                System.Console.WriteLine("Пробуем задать -300.0 °C...");
                temp.Celsius = -300.0;
            }
            catch (System.ArgumentOutOfRangeException ex)
            {
                System.Console.WriteLine($"Перехвачено исключение: {ex.Message}");
            }

            System.Console.WriteLine($"Текущее значение после ошибки: {temp}");
        }
    }
}