using PP.Common;

namespace PP.Menu
{
    public class MenuRunner
    {
        private readonly LevelMenu _level1;
        private readonly LevelMenu _level2;
        private readonly LevelMenu _level3;

        public MenuRunner(
            System.Collections.Generic.List<ITask> level1Tasks,
            System.Collections.Generic.List<ITask> level2Tasks,
            System.Collections.Generic.List<ITask> level3Tasks)
        {
            _level1 = new LevelMenu("Уровень 1: Базовый", level1Tasks, 1);
            _level2 = new LevelMenu("Уровень 2: Средний", level2Tasks, 16);
            _level3 = new LevelMenu("Уровень 3: Продвинутый", level3Tasks, 36);
        }

        public void Run()
        {
            while (true)
            {
                System.Console.Clear();
                System.Console.WriteLine("=== Практикум по C# ===");
                System.Console.WriteLine("1. Уровень 1 — Базовый (задания 1–15)");
                System.Console.WriteLine("2. Уровень 2 — Средний (задания 16–35)");
                System.Console.WriteLine("3. Уровень 3 — Продвинутый (задания 36–50)");
                System.Console.WriteLine("4. Выход (или 0 / q)");
                System.Console.Write("\nВыберите уровень: ");

                string input = System.Console.ReadLine()?.Trim().ToLowerInvariant();

                switch (input)
                {
                    case "1":
                        _level1.Show();
                        break;
                    case "2":
                        _level2.Show();
                        break;
                    case "3":
                        _level3.Show();
                        break;
                    case "4":
                    case "0":
                    case "q":
                        return;
                    default:
                        System.Console.WriteLine("Некорректный ввод. Нажмите Enter...");
                        System.Console.ReadLine();
                        break;
                }
            }
        }
    }
}