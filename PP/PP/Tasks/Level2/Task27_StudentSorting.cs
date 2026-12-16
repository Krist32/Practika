using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level2
{
    public class Student : System.IComparable<Student>
    {
        public Student(string name, double averageGrade)
        {
            Name = string.IsNullOrWhiteSpace(name) ? "Без имени" : name.Trim();
            AverageGrade = averageGrade;
        }

        public string Name { get; }

        public double AverageGrade { get; }

        public int CompareTo(Student other)
        {
            if (other == null)
            {
                return -1;
            }

            // По убыванию среднего балла
            int gradeComparison = other.AverageGrade.CompareTo(AverageGrade);
            if (gradeComparison != 0)
            {
                return gradeComparison;
            }

            return System.String.Compare(Name, other.Name, System.StringComparison.CurrentCulture);
        }

        public override string ToString()
        {
            return $"{Name,-15} | Средний балл: {AverageGrade:F2}";
        }
    }

    public class ByNameComparer : System.Collections.Generic.IComparer<Student>
    {
        public int Compare(Student first, Student second)
        {
            if (ReferenceEquals(first, second))
            {
                return 0;
            }

            if (first == null)
            {
                return -1;
            }

            if (second == null)
            {
                return 1;
            }

            return System.String.Compare(first.Name, second.Name, System.StringComparison.CurrentCulture);
        }
    }

    /// <summary>
    /// Задание 27: сортировка студентов через IComparable и IComparer.
    /// </summary>
    public class Task27_StudentSorting : ITask
    {
        public string Title => "IComparable / IComparer<T> для Student";

        public string Description => "Реализует сортировку списка студентов по убыванию среднего балла через IComparable<Student> и по имени через IComparer<Student>.";

        public string[] Requirements => new[]
        {
            "Класс Student: Name, AverageGrade",
            "Реализовать IComparable<Student> — сортировка по среднему баллу (по убыванию)",
            "Реализовать IComparer<Student> ByNameComparer — сортировка по имени",
            "Продемонстрировать обе сортировки на List<Student>"
        };

        public string Hint => "CompareTo для порядка по умолчанию (по убыванию), отдельный класс ByNameComparer с методом Compare";

        public void Run()
        {
            var students = new System.Collections.Generic.List<Student>
            {
                new Student("Анна", 4.65),
                new Student("Дмитрий", 3.90),
                new Student("Борис", 4.95),
                new Student("Елена", 4.65),
                new Student("Виктор", 4.20)
            };

            System.Console.WriteLine("=== Исходный список ===");
            PrintStudents(students);

            students.Sort();
            System.Console.WriteLine();
            System.Console.WriteLine("=== По среднему баллу (по убыванию, IComparable<Student>) ===");
            PrintStudents(students);

            students.Sort(new ByNameComparer());
            System.Console.WriteLine();
            System.Console.WriteLine("=== По имени (ByNameComparer) ===");
            PrintStudents(students);
        }

        private static void PrintStudents(System.Collections.Generic.List<Student> students)
        {
            foreach (Student student in students)
            {
                System.Console.WriteLine(student.ToString());
            }
        }
    }
}