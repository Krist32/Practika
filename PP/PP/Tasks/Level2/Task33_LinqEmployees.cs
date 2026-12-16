using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using PP.Common;

namespace PP.Tasks.Level2
{
    public class Employee
    {
        public Employee(string name, int age, decimal salary, string department)
        {
            Name = name;
            Age = age;
            Salary = salary;
            Department = department;
        }

        public string Name { get; }

        public int Age { get; }

        public decimal Salary { get; }

        public string Department { get; }

        public override string ToString()
        {
            return $"{Name,-12} | Возраст: {Age,2} | Отдел: {Department,-12} | Зарплата: {Salary,9:F2}";
        }
    }

    public class Task33_LinqEmployees : ITask
    {
        public string Title => "LINQ: сотрудники (top-3, avg по отделу, фильтр)";

        public string Description => "Выполняет LINQ-запросы по списку сотрудников: топ-3 по зарплате, средняя зарплата по отделам и фильтрация по возрасту старше 30.";

        public string[] Requirements => new[]
        {
            "Класс Employee: Name, Age, Salary, Department",
            "Список из 10+ сотрудников",
            "Топ-3 по зарплате (убывание)",
            "Средняя зарплата по каждому отделу (GroupBy + Average)",
            "Сотрудники старше 30 (Where)"
        };

        public string Hint => "OrderByDescending + Take(3), GroupBy + Average по Department и Where(e => e.Age > 30)";

        public void Run()
        {
            var employees = new System.Collections.Generic.List<Employee>
            {
                new Employee("Анна", 28, 95000m, "Development"),
                new Employee("Борис", 34, 145000m, "Development"),
                new Employee("Виктор", 24, 68000m, "QA"),
                new Employee("Галина", 41, 160000m, "Management"),
                new Employee("Дмитрий", 31, 110000m, "Development"),
                new Employee("Елена", 29, 82000m, "QA"),
                new Employee("Жанна", 37, 125000m, "Analytics"),
                new Employee("Игорь", 22, 62000m, "Support"),
                new Employee("Кирилл", 33, 138000m, "Development"),
                new Employee("Мария", 27, 88000m, "Analytics"),
                new Employee("Николай", 45, 152000m, "Management"),
                new Employee("Ольга", 35, 99000m, "QA")
            };

            System.Console.WriteLine("=== 1. Топ-3 по зарплате (по убыванию) ===");
            System.Collections.Generic.List<Employee> topThreeBySalary = employees
                .OrderByDescending(e => e.Salary)
                .Take(3)
                .ToList();

            foreach (Employee emp in topThreeBySalary)
            {
                System.Console.WriteLine(emp.ToString());
            }

            System.Console.WriteLine();
            System.Console.WriteLine("=== 2. Средняя зарплата по отделам ===");
            var avgByDepartment = employees
                .GroupBy(e => e.Department)
                .OrderBy(g => g.Key)
                .Select(g => new
                {
                    Department = g.Key,
                    AverageSalary = g.Average(e => e.Salary),
                    Count = g.Count()
                });

            foreach (var item in avgByDepartment)
            {
                System.Console.WriteLine($"{item.Department,-14} | Средняя: {item.AverageSalary,9:F2} | Сотрудников: {item.Count}");
            }

            System.Console.WriteLine();
            System.Console.WriteLine("=== 3. Сотрудники старше 30 лет ===");
            System.Collections.Generic.List<Employee> olderThanThirty = employees
                .Where(e => e.Age > 30)
                .OrderBy(e => e.Name)
                .ToList();

            foreach (Employee emp in olderThanThirty)
            {
                System.Console.WriteLine(emp.ToString());
            }
        }
    }
}