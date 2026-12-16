using PP.Common;

namespace PP.Menu
{
    public class LevelMenu
    {
        private readonly string _levelTitle;
        private readonly System.Collections.Generic.List<ITask> _tasks;
        private readonly int _startTaskNumber;

        public LevelMenu(string levelTitle, System.Collections.Generic.List<ITask> tasks, int startTaskNumber = 1)
        {
            _levelTitle = levelTitle;
            _tasks = tasks;
            _startTaskNumber = startTaskNumber;
        }

        public void Show()
        {
            while (true)
            {
                System.Console.Clear();
                System.Console.WriteLine($"--- {_levelTitle} ---");

                for (int i = 0; i < _tasks.Count; i++)
                {
                    int taskNumber = _startTaskNumber + i;
                    System.Console.WriteLine($"{i + 1}. {_tasks[i].Title} (№{taskNumber})");
                }

                System.Console.WriteLine($"{_tasks.Count + 1}. Назад (или 0 / q)");
                System.Console.Write("\nВыберите задание: ");

                string input = System.Console.ReadLine()?.Trim().ToLowerInvariant();

                if (input == "0" || input == "q" || input == (_tasks.Count + 1).ToString())
                {
                    return;
                }

                if (int.TryParse(input, out int choice) && choice >= 1 && choice <= _tasks.Count)
                {
                    int taskNumber = _startTaskNumber + choice - 1;
                    RunTask(taskNumber, _tasks[choice - 1]);
                }
                else
                {
                    System.Console.WriteLine("Некорректный ввод. Нажмите Enter и попробуйте снова...");
                    System.Console.ReadLine();
                }
            }
        }

        private void RunTask(int number, ITask task)
        {
            System.Console.Clear();
            System.Console.WriteLine("==================================================");
            System.Console.WriteLine($"Задание {number}. {task.Title}");
            System.Console.WriteLine("--------------------------------------------------");
            System.Console.WriteLine("Описание:");
            System.Console.WriteLine($"  {task.Description}");
            System.Console.WriteLine("\nТребования:");
            foreach (string req in task.Requirements)
            {
                System.Console.WriteLine($"  - {req}");
            }

            if (!string.IsNullOrWhiteSpace(task.Hint))
            {
                System.Console.WriteLine("\nПодсказка:");
                System.Console.WriteLine($"  {task.Hint}");
            }

            System.Console.WriteLine("--------------------------------------------------\n");

            try
            {
                task.Run();
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"\n[Ошибка выполнения]: {ex.Message}");
            }

            System.Console.WriteLine("\nНажмите Enter для возврата в меню...");
            System.Console.ReadLine();
        }
    }
}