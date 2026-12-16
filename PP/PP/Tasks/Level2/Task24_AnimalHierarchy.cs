using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level2
{
    public abstract class Animal
    {
        protected Animal(string name)
        {
            Name = string.IsNullOrWhiteSpace(name) ? "Безымянный" : name.Trim();
        }

        public string Name { get; }

        public abstract string MakeSound();

        public override string ToString()
        {
            return $"{GetType().Name} (Имя: {Name})";
        }
    }

    public class Dog : Animal
    {
        public Dog(string name)
            : base(name)
        {
        }

        public override string MakeSound()
        {
            return "Гав-гав!";
        }
    }

    public class Cat : Animal
    {
        public Cat(string name)
            : base(name)
        {
        }

        public override string MakeSound()
        {
            return "Мяу!";
        }
    }

    public class Bird : Animal
    {
        public Bird(string name)
            : base(name)
        {
        }

        public override string MakeSound()
        {
            return "Чирик-чирик!";
        }

        public string Fly()
        {
            return $"{Name} взлетает и машет крыльями.";
        }
    }
    public class Task24_AnimalHierarchy : ITask
    {
        public string Title => "ООП: Animal -> Dog/Cat/Bird";

        public string Description => "Реализует абстрактный класс Animal и наследников Dog, Cat, Bird, демонстрируя полиморфный вызов методов.";

        public string[] Requirements => new[]
        {
            "Абстрактный класс Animal: свойство Name, абстрактный метод MakeSound(), переопределённый ToString()",
            "Классы Dog, Cat, Bird — наследники, реализуют MakeSound()",
            "Bird дополнительно имеет метод Fly()",
            "List<Animal> с разными животными, вызов MakeSound() в цикле"
        };

        public string Hint => "abstract class Animal, override MakeSound() и ToString(), List<Animal> и проверка is Bird";

        public void Run()
        {
            var animals = new System.Collections.Generic.List<Animal>
            {
                new Dog("Рекс"),
                new Cat("Барсик"),
                new Bird("Кеша"),
                new Dog("Шарик"),
                new Bird("Воробей")
            };

            foreach (Animal animal in animals)
            {
                System.Console.WriteLine($"{animal} -> звук: {animal.MakeSound()}");

                if (animal is Bird bird)
                {
                    System.Console.WriteLine($"  Дополнительно: {bird.Fly()}");
                }
            }
        }
    }
}