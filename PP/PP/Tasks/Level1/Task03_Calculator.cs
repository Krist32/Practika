using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using PP.Common;

namespace PP.Tasks.Level1
{
    public class Task03_Calculator : ITask
    {

        public string Title => "Калькулятор с делением на ноль";

        public string Description => "Принимает два числа и оператор (+, -, *, /), выводит результат и безопасно обрабатывает деление на ноль.";

        public string[] Requirements => new[]
        {
            "Оператор обрабатывать через switch",
            "При делении на ноль — вывести сообщение об ошибке, не ронять приложение",
            "Некорректный оператор — вывести «Неизвестная операция»",
            "Ввод чисел — через double.Parse или TryParse"
        };

        public string Hint => "double.TryParse, switch, проверка делителя на 0";

        public void Run()
        {
            double firstNumber = ReadDouble("Введите первое число: ");
            double secondNumber = ReadDouble("Введите второе число: ");

            Console.Write("Введите оператор (+, -, *, /): ");
            string operation = Console.ReadLine()?.Trim();

            switch (operation)
            {
                case "+":
                    Console.WriteLine($"Результат: {firstNumber + secondNumber}");
                    break;

                case "-":
                    Console.WriteLine($"Результат: {firstNumber - secondNumber}");
                    break;

                case "*":
                    Console.WriteLine($"Результат: {firstNumber * secondNumber}");
                    break;

                case "/":
                    if (secondNumber == 0)
                    {
                        Console.WriteLine("Ошибка: деление на ноль невозможно.");
                    }
                    else
                    {
                        Console.WriteLine($"Результат: {firstNumber / secondNumber}");
                    }
                    break;

                default:
                    Console.WriteLine("Неизвестная операция");
                    break;
            }
        }

        private static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim().Replace(',', '.');

                if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double number))
                {
                    return number;
                }

                Console.WriteLine("Некорректное число. Попробуйте ещё раз.");
            }
        }
    }
}