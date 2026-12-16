using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using PP.Common;

namespace PP.Tasks.Level2
{
    public class Point : System.IEquatable<Point>
    {
        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

        public int X { get; }

        public int Y { get; }

        public bool Equals(Point other)
        {
            if (ReferenceEquals(null, other))
            {
                return false;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            return X == other.X && Y == other.Y;
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as Point);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = (hash * 31) + X.GetHashCode();
                hash = (hash * 31) + Y.GetHashCode();
                return hash;
            }
        }

        public static bool operator ==(Point left, Point right)
        {
            if (ReferenceEquals(left, null))
            {
                return ReferenceEquals(right, null);
            }

            return left.Equals(right);
        }

        public static bool operator !=(Point left, Point right)
        {
            return !(left == right);
        }

        public override string ToString()
        {
            return $"({X}; {Y})";
        }
    }
    public class Task28_PointEquality : ITask
    {
        public string Title => "Equals / GetHashCode для Point";

        public string Description => "Реализует IEquatable<Point>, Equals и GetHashCode для класса Point и проверяет уникальность элементов в HashSet<Point>.";

        public string[] Requirements => new[]
        {
            "Переопределить Equals(object) и GetHashCode()",
            "Реализовать IEquatable<Point>",
            "Проверить: две точки с одинаковыми координатами равны",
            "Проверить в HashSet<Point>: добавление дубликата не увеличивает Count"
        };

        public string Hint => "Согласованность Equals и GetHashCode, проверка через HashSet<Point>.Count до и после добавления дубля";

        public void Run()
        {
            var p1 = new Point(3, 7);
            var p2 = new Point(3, 7);
            var p3 = new Point(7, 3);

            System.Console.WriteLine($"p1 = {p1}, p2 = {p2}, p3 = {p3}");
            System.Console.WriteLine($"p1.Equals(p2)         = {p1.Equals(p2)}");
            System.Console.WriteLine($"p1.Equals((object)p2) = {p1.Equals((object)p2)}");
            System.Console.WriteLine($"p1 == p2              = {p1 == p2}");
            System.Console.WriteLine($"p1.Equals(p3)         = {p1.Equals(p3)}");
            System.Console.WriteLine($"GetHashCode p1 == p2  = {p1.GetHashCode() == p2.GetHashCode()}");

            System.Console.WriteLine();
            var uniquePoints = new System.Collections.Generic.HashSet<Point>();
            uniquePoints.Add(p1);
            System.Console.WriteLine($"Добавили p1 {p1} -> Count = {uniquePoints.Count}");

            uniquePoints.Add(p3);
            System.Console.WriteLine($"Добавили p3 {p3} -> Count = {uniquePoints.Count}");

            bool addedDuplicate = uniquePoints.Add(p2);
            System.Console.WriteLine($"Попытка добавить дубликат p2 {p2}: добавлен = {addedDuplicate}, Count = {uniquePoints.Count}");
        }
    }
}