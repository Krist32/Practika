using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level2
{
    public interface IDiscountStrategy
    {
        string Name { get; }

        decimal Apply(decimal price);
    }

    public class NoDiscount : IDiscountStrategy
    {
        public string Name => "Без скидки (0%)";

        public decimal Apply(decimal price)
        {
            ValidatePrice(price);
            return price;
        }

        private static void ValidatePrice(decimal price)
        {
            if (price < 0m)
            {
                throw new System.ArgumentOutOfRangeException(nameof(price), "Цена не может быть отрицательной.");
            }
        }
    }

    public class VipDiscount : IDiscountStrategy
    {
        private const decimal DiscountRate = 0.10m;

        public string Name => "VIP-скидка (10%)";

        public decimal Apply(decimal price)
        {
            if (price < 0m)
            {
                throw new System.ArgumentOutOfRangeException(nameof(price), "Цена не может быть отрицательной.");
            }

            return price * (1m - DiscountRate);
        }
    }

    public class PromoDiscount : IDiscountStrategy
    {
        private const decimal DiscountRate = 0.20m;

        public string Name => "Промо-скидка (20%)";

        public decimal Apply(decimal price)
        {
            if (price < 0m)
            {
                throw new System.ArgumentOutOfRangeException(nameof(price), "Цена не может быть отрицательной.");
            }

            return price * (1m - DiscountRate);
        }
    }

    public class PriceCalculator
    {
        private IDiscountStrategy _strategy;

        public PriceCalculator(IDiscountStrategy strategy)
        {
            _strategy = strategy ?? throw new System.ArgumentNullException(nameof(strategy));
        }

        public string StrategyName => _strategy.Name;

        public void SetStrategy(IDiscountStrategy strategy)
        {
            _strategy = strategy ?? throw new System.ArgumentNullException(nameof(strategy));
        }

        public decimal Calculate(decimal originalPrice)
        {
            return _strategy.Apply(originalPrice);
        }
    }

    public class Task26_DiscountStrategy : ITask
    {
        public string Title => "Паттерн «Стратегия» (скидки)";

        public string Description => "Реализует калькулятор цены с паттерном «Стратегия» для вариантов без скидки, VIP (10%) и промо (20%).";

        public string[] Requirements => new[]
        {
            "Интерфейс IDiscountStrategy с методом Apply(decimal price)",
            "Реализации: NoDiscount, VipDiscount (10%), PromoDiscount (20%)",
            "Класс PriceCalculator, принимающий стратегию в конструкторе",
            "Демонстрация расчёта для всех трёх стратегий без изменения PriceCalculator"
        };

        public string Hint => "Интерфейс IDiscountStrategy, тип decimal для денег, внедрение стратегии через конструктор PriceCalculator";

        public void Run()
        {
            decimal basePrice = 2500.00m;
            var strategies = new IDiscountStrategy[]
            {
                new NoDiscount(),
                new VipDiscount(),
                new PromoDiscount()
            };

            System.Console.WriteLine($"Базовая цена: {basePrice:F2} руб.\n");

            var calculator = new PriceCalculator(strategies[0]);
            foreach (IDiscountStrategy strategy in strategies)
            {
                calculator.SetStrategy(strategy);
                decimal finalPrice = calculator.Calculate(basePrice);
                System.Console.WriteLine($"{calculator.StrategyName,-22} -> Итого: {finalPrice:F2} руб.");
            }
        }
    }
}