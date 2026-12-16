using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;

namespace PP.Tasks.Level2
{
    public sealed class FileWriter : System.IDisposable
    {
        private readonly string _filePath;
        private System.IO.StreamWriter _writer;
        private bool _disposed;

        public FileWriter(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new System.ArgumentException("Путь к файлу не должен быть пустым.", nameof(filePath));
            }

            _filePath = filePath;
            _writer = new System.IO.StreamWriter(_filePath, append: false, encoding: System.Text.Encoding.UTF8);
        }

        public string FilePath => _filePath;

        public void WriteLine(string text)
        {
            if (_disposed || _writer == null)
            {
                System.Console.WriteLine($"[Предупреждение] Попытка записи в закрытый файл \"{_filePath}\" проигнорирована: \"{text}\"");
                return;
            }

            _writer.WriteLine(text);
            _writer.Flush();
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            if (_writer != null)
            {
                _writer.Flush();
                _writer.Close();
                _writer.Dispose();
                _writer = null;
            }

            _disposed = true;
        }
    }

    public class Task31_DisposableFileWriter : ITask
    {
        public string Title => "IDisposable + using";

        public string Description => "Реализует обёртку FileWriter над StreamWriter с IDisposable, демонстрируя классический блок using и using var.";

        public string[] Requirements => new[]
        {
            "Класс FileWriter с полем StreamWriter",
            "Реализовать Dispose() (закрыть StreamWriter)",
            "Продемонстрировать использование через using",
            "Дополнительно: продемонстрировать using-декларацию (C# 8+, using var)"
        };

        public string Hint => "Освобождение StreamWriter в Dispose(), защита от повторного вызова и безопасная запись после закрытия";

        public void Run()
        {
            string tempDir = System.IO.Path.GetTempPath();
            string classicFile = System.IO.Path.Combine(tempDir, "pp_task31_classic.txt");
            string varFile = System.IO.Path.Combine(tempDir, "pp_task31_using_var.txt");

            FileWriter closedWriterRef;
            using (var writer = new FileWriter(classicFile))
            {
                writer.WriteLine("Строка 1 (внутри блока using)");
                writer.WriteLine("Строка 2 (внутри блока using)");
                closedWriterRef = writer;
            }

            System.Console.WriteLine($"Файл закрыт после блока using: {classicFile}");
            closedWriterRef.WriteLine("Строка 3 (попытка записи после выхода из using)");

            WriteWithUsingVar(varFile);
            System.Console.WriteLine($"Файл записан через using var: {varFile}");

            System.Console.WriteLine("Содержимое первого файла:");
            System.Console.WriteLine(System.IO.File.ReadAllText(classicFile, System.Text.Encoding.UTF8));

            System.Console.WriteLine("Содержимое второго файла:");
            System.Console.WriteLine(System.IO.File.ReadAllText(varFile, System.Text.Encoding.UTF8));
        }

        private static void WriteWithUsingVar(string filePath)
        {
            using var writer = new FileWriter(filePath);
            writer.WriteLine("Строка через using var #1");
            writer.WriteLine("Строка через using var #2");
        }
    }
}