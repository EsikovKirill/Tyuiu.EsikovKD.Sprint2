using System;

using Tyuiu.EsikovKD.Sprint2.Task3.V27.Lib;

namespace Tyuiu.EsikovKD.Sprint2.Task3.V27
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #2 | Выполнил: Есиков К. Д. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #2                                                               *");
            Console.WriteLine("* Тема: Создания итогового решения по спринту                             *");
            Console.WriteLine("* Задание #3                                                              *");
            Console.WriteLine("* Вариант #27                                                             *");
            Console.WriteLine("* Выполнил: Есиков Кирилл Дмитриевич | ИБКСб-26-1                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Написать программу, которая вычисляет требуемое значение функции        *");
            Console.WriteLine("* Y с использованием вложенных операторов if-else, где пользователь       *");
            Console.WriteLine("* вводит значение переменной X с клавиатуры. Округлить полученное         *");
            Console.WriteLine("* значение до трех знаков после запятой.                                  *");
            Console.WriteLine("* Функция:                                                                *");
            Console.WriteLine("* x*((x+1)/(sin(x^2)+x-0.5))^x, если x > 0                                *");
            Console.WriteLine("* (x^2-cos(x^2)+4)/(x^2-sin(x^2)+12), если x = 0                          *");
            Console.WriteLine("* (1+1/x^2)^2, если -31 < x < 0                                           *");
            Console.WriteLine("* x+sin(x^5)+x^3-(2/x), если x < -31                                      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.Write("x = ");
            double x = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            DataService ds = new DataService();
            Console.WriteLine("y = " + ds.Calculate(x));

            Console.ReadKey();
        }
    }
}