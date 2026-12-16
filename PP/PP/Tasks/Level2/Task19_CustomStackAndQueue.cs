using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level2
{
    public class MyStack<T>
    {
        private T[] _items;
        private int _count;

        public MyStack(int initialCapacity = 4)
        {
            if (initialCapacity <= 0)
            {
                initialCapacity = 4;
            }

            _items = new T[initialCapacity];
            _count = 0;
        }

        public int Count => _count;

        public bool IsEmpty => _count == 0;

        public void Push(T item)
        {
            if (_count == _items.Length)
            {
                Resize(_items.Length * 2);
            }

            _items[_count] = item;
            _count++;
        }

        public T Pop()
        {
            if (IsEmpty)
            {
                throw new System.InvalidOperationException("Стек пуст. Невозможно извлечь элемент.");
            }

            _count--;
            T item = _items[_count];
            _items[_count] = default(T);
            return item;
        }

        public T Peek()
        {
            if (IsEmpty)
            {
                throw new System.InvalidOperationException("Стек пуст. Невозможно просмотреть вершину.");
            }

            return _items[_count - 1];
        }

        private void Resize(int newCapacity)
        {
            var newArray = new T[newCapacity];
            System.Array.Copy(_items, newArray, _count);
            _items = newArray;
        }
    }

    public class MyQueue<T>
    {
        private T[] _items;
        private int _head;
        private int _tail;
        private int _count;

        public MyQueue(int initialCapacity = 4)
        {
            if (initialCapacity <= 0)
            {
                initialCapacity = 4;
            }

            _items = new T[initialCapacity];
            _head = 0;
            _tail = 0;
            _count = 0;
        }

        public int Count => _count;

        public bool IsEmpty => _count == 0;

        public void Enqueue(T item)
        {
            if (_count == _items.Length)
            {
                Resize(_items.Length * 2);
            }

            _items[_tail] = item;
            _tail = (_tail + 1) % _items.Length;
            _count++;
        }

        public T Dequeue()
        {
            if (IsEmpty)
            {
                throw new System.InvalidOperationException("Очередь пуста. Невозможно извлечь элемент.");
            }

            T item = _items[_head];
            _items[_head] = default(T);
            _head = (_head + 1) % _items.Length;
            _count--;
            return item;
        }

        public T Peek()
        {
            if (IsEmpty)
            {
                throw new System.InvalidOperationException("Очередь пуста. Невозможно просмотреть первый элемент.");
            }

            return _items[_head];
        }

        private void Resize(int newCapacity)
        {
            var newArray = new T[newCapacity];
            for (int i = 0; i < _count; i++)
            {
                newArray[i] = _items[(_head + i) % _items.Length];
            }

            _items = newArray;
            _head = 0;
            _tail = _count;
        }
    }

    public class Task19_CustomStackAndQueue : ITask
    {
        public string Title => "Свой стек/очередь на массиве";

        public string Description => "Реализует обобщённые коллекции MyStack<T> и MyQueue<T> на массиве с автоматическим удвоением ёмкости и обработкой пустого состояния.";

        public string[] Requirements => new[]
        {
            "MyStack<T>: Push, Pop, Peek, Count, IsEmpty",
            "MyQueue<T>: Enqueue, Dequeue, Peek, Count, IsEmpty",
            "Расширение внутреннего массива в 2 раза при переполнении",
            "InvalidOperationException при Pop/Dequeue/Peek на пустой коллекции"
        };

        public string Hint => "Внутренний массив T[], удвоение размера через Array.Copy, кольцевой индекс (idx + 1) % length для очереди";

        public void Run()
        {
            DemonstrateStack();
            System.Console.WriteLine();
            DemonstrateQueue();
        }

        private static void DemonstrateStack()
        {
            System.Console.WriteLine("=== Демонстрация MyStack<int> (начальная ёмкость 2) ===");
            var stack = new MyStack<int>(2);

            for (int value = 10; value <= 50; value += 10)
            {
                stack.Push(value);
                System.Console.WriteLine($"Push({value}) -> Count = {stack.Count}");
            }

            System.Console.WriteLine($"Peek() -> {stack.Peek()} (Count = {stack.Count})");

            while (!stack.IsEmpty)
            {
                int popped = stack.Pop();
                System.Console.WriteLine($"Pop() -> {popped} (осталось: {stack.Count})");
            }

            try
            {
                stack.Pop();
            }
            catch (System.InvalidOperationException ex)
            {
                System.Console.WriteLine($"Ожидаемое исключение на пустом стеке: {ex.Message}");
            }
        }

        private static void DemonstrateQueue()
        {
            System.Console.WriteLine("=== Демонстрация MyQueue<string> (начальная ёмкость 2) ===");
            var queue = new MyQueue<string>(2);

            queue.Enqueue("Первый");
            queue.Enqueue("Второй");
            System.Console.WriteLine($"Добавили 2 элемента -> Count = {queue.Count}, Peek = {queue.Peek()}");

            System.Console.WriteLine($"Dequeue() -> {queue.Dequeue()}");

            queue.Enqueue("Третий");
            queue.Enqueue("Четвёртый");
            queue.Enqueue("Пятый");
            System.Console.WriteLine($"После расширения и новых вставок -> Count = {queue.Count}");

            while (!queue.IsEmpty)
            {
                string item = queue.Dequeue();
                System.Console.WriteLine($"Dequeue() -> {item} (осталось: {queue.Count})");
            }

            try
            {
                queue.Dequeue();
            }
            catch (System.InvalidOperationException ex)
            {
                System.Console.WriteLine($"Ожидаемое исключение на пустой очереди: {ex.Message}");
            }
        }
    }
}