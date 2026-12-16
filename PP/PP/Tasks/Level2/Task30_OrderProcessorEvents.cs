using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level2
{
    public class InsufficientFundsException : System.Exception
    {
        public InsufficientFundsException(decimal currentBalance, decimal requestedAmount)
            : base($"Недостаточно средств на счёте. Баланс: {currentBalance:F2}, запрошено: {requestedAmount:F2}.")
        {
            CurrentBalance = currentBalance;
            RequestedAmount = requestedAmount;
        }

        public decimal CurrentBalance { get; }

        public decimal RequestedAmount { get; }
    }

    public class BankAccount
    {
        private decimal _balance;

        public BankAccount(decimal initialBalance = 0m)
        {
            if (initialBalance < 0m)
            {
                throw new System.ArgumentOutOfRangeException(nameof(initialBalance), "Начальный баланс не может быть отрицательным.");
            }

            _balance = initialBalance;
        }

        public decimal Balance => _balance;

        public void Deposit(decimal amount)
        {
            if (amount <= 0m)
            {
                throw new System.ArgumentOutOfRangeException(nameof(amount), "Сумма пополнения должна быть больше нуля.");
            }

            _balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0m)
            {
                throw new System.ArgumentOutOfRangeException(nameof(amount), "Сумма снятия должна быть больше нуля.");
            }

            if (amount > _balance)
            {
                throw new InsufficientFundsException(_balance, amount);
            }

            _balance -= amount;
        }
    }

    public class Task30_BankAccountException : ITask
    {
        public string Title => "BankAccount + свой Exception";

        public string Description => "Реализует класс BankAccount с защищённым балансом и выбрасывает InsufficientFundsException при превышении остатка.";

        public string[] Requirements => new[]
        {
            "Класс BankAccount с приватным балансом",
            "Методы Deposit(decimal), Withdraw(decimal)",
            "Свой класс InsufficientFundsException : Exception",
            "Withdraw бросает исключение, если сумма больше баланса",
            "Продемонстрировать успешное снятие и попытку снять больше баланса через try/catch"
        };

        public string Hint => "Приватное поле _balance, проверка amount > _balance в Withdraw и перехват InsufficientFundsException";

        public void Run()
        {
            var account = new BankAccount(1000m);
            System.Console.WriteLine($"Начальный баланс: {account.Balance:F2}");

            account.Deposit(500m);
            System.Console.WriteLine($"После пополнения на 500.00: {account.Balance:F2}");

            account.Withdraw(400m);
            System.Console.WriteLine($"После успешного снятия 400.00: {account.Balance:F2}");

            try
            {
                System.Console.WriteLine("Пробуем снять 2000.00...");
                account.Withdraw(2000m);
            }
            catch (InsufficientFundsException ex)
            {
                System.Console.WriteLine($"Перехвачено исключение: {ex.Message}");
            }

            System.Console.WriteLine($"Итоговый баланс (не ушёл в минус): {account.Balance:F2}");
        }
    }
}