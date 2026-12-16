using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level2
{
    public enum NotificationType
    {
        Email,
        Sms,
        Push
    }

    public interface INotification
    {
        void Send(string message);
    }

    public class EmailNotification : INotification
    {
        public void Send(string message)
        {
            System.Console.WriteLine($"[Email] {message}");
        }
    }

    public class SmsNotification : INotification
    {
        public void Send(string message)
        {
            System.Console.WriteLine($"[SMS] {message}");
        }
    }

    public class PushNotification : INotification
    {
        public void Send(string message)
        {
            System.Console.WriteLine($"[Push] {message}");
        }
    }

    public static class NotificationFactory
    {
        public static INotification Create(NotificationType type)
        {
            switch (type)
            {
                case NotificationType.Email:
                    return new EmailNotification();
                case NotificationType.Sms:
                    return new SmsNotification();
                case NotificationType.Push:
                    return new PushNotification();
                default:
                    throw new System.ArgumentOutOfRangeException(nameof(type), type, "Неизвестный тип уведомления.");
            }
        }
    }

    public class Task29_NotificationFactory : ITask
    {
        public string Title => "Паттерн «Фабрика» (уведомления)";

        public string Description => "Создаёт уведомления через NotificationFactory по значению NotificationType и отправляет сообщения.";

        public string[] Requirements => new[]
        {
            "Интерфейс INotification с методом Send(string message)",
            "Реализации: EmailNotification, SmsNotification, PushNotification",
            "NotificationFactory.Create(NotificationType type) возвращает нужную реализацию",
            "enum NotificationType { Email, Sms, Push }",
            "Продемонстрировать создание и отправку через фабрику"
        };

        public string Hint => "Switch по enum NotificationType в фабричном методе Create";

        public void Run()
        {
            NotificationType[] types =
            {
                NotificationType.Email,
                NotificationType.Sms,
                NotificationType.Push
            };

            foreach (NotificationType type in types)
            {
                INotification notification = NotificationFactory.Create(type);
                notification.Send($"Тестовое уведомление по каналу {type}.");
            }
        }
    }
}