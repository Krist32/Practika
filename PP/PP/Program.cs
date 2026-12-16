using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PP.Common;
using PP.Menu;
using PP.Tasks.Level1;
using PP.Tasks.Level2;

namespace PP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var level1Tasks = new List<ITask>
    {
        new Task01_HelloWorld(),
        new Task02_Primitives(),
        new Task03_Calculator(),
        new Task04_EvenOdd(),
        new Task05_MultiplicationTable(),
        new Task06_DigitSum(),
        new Task07_ReverseString(),
        new Task08_FizzBuzz(),
        new Task09_ArrayMinMax(),
        new Task10_LinearSearch(),
        new Task11_VowelsAndConsonants(),
        new Task12_Factorial(),
        new Task13_Palindrome(),
        new Task14_Fibonacci(),
        new Task15_PasswordGenerator()
    };
            var level2Tasks = new List<ITask>
            {
                new Task16_StringExtensions(),
                new Task17_StringBuilderVsConcat(),
                new Task18_TryParseVsTryCatch(),
                new Task19_CustomStackAndQueue(),
                new Task20_GenericsSwapAndMax(),
                new Task21_DaysOfWeekEnum(),
                new Task22_ParamsAndOverload(),
                new Task23_NullableOperators(),
                new Task24_AnimalHierarchy(),
                new Task25_ShapesSorting(),
                new Task26_DiscountStrategy(),
                new Task27_StudentSorting(),
                new Task28_PointEquality(),
                new Task29_NotificationFactory(),
                new Task30_BankAccountException(),
                new Task31_DisposableFileWriter(),
                new Task32_TemperatureValidation(),
                new Task33_LinqEmployees(),
                new Task34_LinqGroupWordsByFirstLetter()
            };
            var level3Tasks = new List<ITask>();



            var menu = new MenuRunner(level1Tasks, level2Tasks, level3Tasks);
            menu.Run();
        }
    }
}