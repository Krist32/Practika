using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level2
{
    public interface IShape
    {
        string Name { get; }

        double Area();

        double Perimeter();
    }

    public class Circle : IShape
    {
        public Circle(double radius)
        {
            if (radius <= 0)
            {
                throw new System.ArgumentOutOfRangeException(nameof(radius), "Радиус должен быть больше нуля.");
            }

            Radius = radius;
        }

        public double Radius { get; }

        public string Name => $"Круг (r = {Radius:F2})";

        public double Area()
        {
            return System.Math.PI * Radius * Radius;
        }

        public double Perimeter()
        {
            return 2 * System.Math.PI * Radius;
        }
    }

    public class Rectangle : IShape
    {
        public Rectangle(double width, double height)
        {
            if (width <= 0 || height <= 0)
            {
                throw new System.ArgumentOutOfRangeException("Стороны прямоугольника должны быть больше нуля.");
            }

            Width = width;
            Height = height;
        }

        public double Width { get; }

        public double Height { get; }

        public string Name => $"Прямоугольник ({Width:F2} x {Height:F2})";

        public double Area()
        {
            return Width * Height;
        }

        public double Perimeter()
        {
            return 2 * (Width + Height);
        }
    }

    public class Triangle : IShape
    {
        public Triangle(double sideA, double sideB, double sideC)
        {
            if (sideA <= 0 || sideB <= 0 || sideC <= 0)
            {
                throw new System.ArgumentOutOfRangeException("Стороны треугольника должны быть больше нуля.");
            }

            if (sideA + sideB <= sideC || sideA + sideC <= sideB || sideB + sideC <= sideA)
            {
                throw new System.ArgumentException("Нарушено неравенство треугольника.");
            }

            SideA = sideA;
            SideB = sideB;
            SideC = sideC;
        }

        public double SideA { get; }

        public double SideB { get; }

        public double SideC { get; }

        public string Name => $"Треугольник ({SideA:F2}, {SideB:F2}, {SideC:F2})";

        public double Area()
        {
            double semiPerimeter = Perimeter() / 2.0;
            return System.Math.Sqrt(
                semiPerimeter *
                (semiPerimeter - SideA) *
                (semiPerimeter - SideB) *
                (semiPerimeter - SideC));
        }

        public double Perimeter()
        {
            return SideA + SideB + SideC;
        }
    }

    public class Task25_ShapesSorting : ITask
    {
        public string Title => "Интерфейс IShape + сортировка фигур";

        public string Description => "Реализует интерфейс IShape для круга, прямоугольника и треугольника и сортирует набор фигур по площади.";

        public string[] Requirements => new[]
        {
            "Интерфейс IShape с методами Area() и Perimeter()",
            "Классы Circle, Rectangle, Triangle реализуют IShape",
            "List<IShape> из 5+ фигур",
            "Сортировка по возрастанию площади и вывод до и после сортировки"
        };

        public string Hint => "interface IShape, формула Герона для треугольника, shapes.Sort((a, b) => a.Area().CompareTo(b.Area()))";

        public void Run()
        {
            var shapes = new System.Collections.Generic.List<IShape>
            {
                new Circle(5.0),
                new Rectangle(3.0, 4.0),
                new Triangle(3.0, 4.0, 5.0),
                new Circle(1.5),
                new Rectangle(6.0, 2.5),
                new Triangle(5.0, 5.0, 6.0)
            };

            System.Console.WriteLine("=== До сортировки ===");
            PrintShapes(shapes);

            shapes.Sort((first, second) => first.Area().CompareTo(second.Area()));

            System.Console.WriteLine();
            System.Console.WriteLine("=== После сортировки по возрастанию площади ===");
            PrintShapes(shapes);
        }

        private static void PrintShapes(System.Collections.Generic.List<IShape> shapes)
        {
            foreach (IShape shape in shapes)
            {
                System.Console.WriteLine(
                    $"{shape.Name,-34} | Площадь = {shape.Area(),7:F2} | Периметр = {shape.Perimeter(),7:F2}");
            }
        }
    }
}