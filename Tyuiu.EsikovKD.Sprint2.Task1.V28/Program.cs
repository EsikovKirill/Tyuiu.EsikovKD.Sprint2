using System;

using Tyuiu.EsikovKD.Sprint2.Task1.V28.Lib;

namespace Tyuiu.EsikovKD.Sprint2.Task1.V28
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #2 | Выполнил: Есиков К. Д. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #2                                                               *");
            Console.WriteLine("* Тема: Создания итогового решения по спринту                             *");
            Console.WriteLine("* Задание #1                                                              *");
            Console.WriteLine("* Вариант #28                                                             *");
            Console.WriteLine("* Выполнил: Есиков Кирилл Дмитриевич | ИБКСб-26-1                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Написать программу из операций сравнения (==, !=, <, >, <=, >=,         *");
            Console.WriteLine("* последовательность можно чередовать, но использовать один раз в         *");
            Console.WriteLine("* выражении) и логических операций (|, &, ||, &&, !, ^,                   *");
            Console.WriteLine("* последовательность операций не должна нарушаться), а также              *");
            Console.WriteLine("* арифметических выражений, которая вернет логическую                     *");
            Console.WriteLine("* последовательность (массив): (True, False, True, False, True,           *");
            Console.WriteLine("* False), при a = 247, b = 654, c = 671, d = 671                          *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            int a = 247;
            int b = 654;
            int c = 671;
            int d = 671;
            DataService ds = new DataService();
            bool[] res = ds.GetLogicOperations(a, b, c, d);
            Console.WriteLine("a = " + a + ", b = " + b + ", c = " + c + ", d = " + d);
            Console.WriteLine("(" + string.Join(", ", res) + ")");

            Console.ReadKey();
        }
    }
}