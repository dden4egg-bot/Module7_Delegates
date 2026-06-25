using System;
using System.Collections.Generic;
using System.Linq;

namespace Module7_Delegates
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Модуль 7 – Делегати");
                Console.WriteLine("Оберіть завдання (1 або 2) або 0 для виходу:");
                string choice = Console.ReadLine();
                if (choice == "0") break;

                switch (choice)
                {
                    case "1": Task1(); break;
                    case "2": Task2(); break;
                    default: Console.WriteLine("Невірний вибір."); break;
                }
                Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
                Console.ReadKey();
            }
        }

        // ------------------------------------------------------------
        // Завдання 1 – Робота з масивами через делегати
        // ------------------------------------------------------------
        static void Task1()
        {
            int[] numbers = GenerateRandomArray(20, 0, 100);
            Console.WriteLine("Згенерований масив:");
            Console.WriteLine(string.Join(", ", numbers));

            // Використання методу Filter з різними предикатами
            var evenNumbers = Filter(numbers, IsEven);
            var oddNumbers = Filter(numbers, IsOdd);
            var primeNumbers = Filter(numbers, IsPrime);
            var fibonacciNumbers = Filter(numbers, IsFibonacci);

            Console.WriteLine("\nПарні числа: " + string.Join(", ", evenNumbers));
            Console.WriteLine("Непарні числа: " + string.Join(", ", oddNumbers));
            Console.WriteLine("Прості числа: " + string.Join(", ", primeNumbers));
            Console.WriteLine("Числа Фібоначчі: " + string.Join(", ", fibonacciNumbers));

            // Додатково – демонстрація вбудованого делегата Predicate<T>
            // Можна використовувати Array.FindAll, але ми реалізували власний Filter.
        }

        // Універсальний метод фільтрації з використанням делегата Func<int, bool>
        static int[] Filter(int[] source, Func<int, bool> predicate)
        {
            List<int> result = new List<int>();
            foreach (int item in source)
            {
                if (predicate(item))
                    result.Add(item);
            }
            return result.ToArray();
        }

        // Предикати для перевірки
        static bool IsEven(int n) => n % 2 == 0;
        static bool IsOdd(int n) => n % 2 != 0;

        static bool IsPrime(int n)
        {
            if (n < 2) return false;
            if (n == 2) return true;
            if (n % 2 == 0) return false;
            for (int i = 3; i * i <= n; i += 2)
                if (n % i == 0) return false;
            return true;
        }

        static bool IsFibonacci(int n)
        {
            if (n < 0) return false;
            // Перевірка: число є числом Фібоначчі, якщо 5*n^2 + 4 або 5*n^2 - 4 є квадратом
            double sqrt1 = Math.Sqrt(5 * Math.Pow(n, 2) + 4);
            double sqrt2 = Math.Sqrt(5 * Math.Pow(n, 2) - 4);
            return sqrt1 == Math.Floor(sqrt1) || sqrt2 == Math.Floor(sqrt2);
        }

        static int[] GenerateRandomArray(int size, int min, int max)
        {
            Random rand = new Random();
            int[] arr = new int[size];
            for (int i = 0; i < size; i++)
                arr[i] = rand.Next(min, max + 1);
            return arr;
        }

        // ------------------------------------------------------------
        // Завдання 2 – Використання Action, Predicate, Func
        // ------------------------------------------------------------
        static void Task2()
        {
            Console.WriteLine("Використання Action (void-методи без параметрів):");
            Action showTime = ShowTime;
            Action showDate = ShowDate;
            Action showDayOfWeek = ShowDayOfWeek;

            showTime();
            showDate();
            showDayOfWeek();

            Console.WriteLine("\nВикористання Func (методи, що повертають значення):");
            Func<double, double, double> rectArea = CalculateRectangleArea;
            Func<double, double, double, double> triangleArea = CalculateTriangleArea;

            double rectW = 5.5, rectH = 3.2;
            double triBase = 4.0, triHeight = 6.0; // для трикутника використовуємо основу та висоту

            Console.WriteLine($"Площа прямокутника {rectW} x {rectH} = {rectArea(rectW, rectH):F2}");
            Console.WriteLine($"Площа трикутника з основою {triBase} та висотою {triHeight} = {triangleArea(triBase, triHeight, 0):F2}");

            // Демонстрація Predicate (повертає bool)
            Console.WriteLine("\nВикористання Predicate (перевірка числа на парність):");
            Predicate<int> isEvenPredicate = IsEven;
            int testNumber = 42;
            Console.WriteLine($"Число {testNumber} парне? {isEvenPredicate(testNumber)}");
            testNumber = 33;
            Console.WriteLine($"Число {testNumber} парне? {isEvenPredicate(testNumber)}");

            // Також можна використовувати лямбда-вирази
            Console.WriteLine("\nЛямбда-вирази з делегатами:");
            Func<int, bool> isOddLambda = n => n % 2 != 0;
            Console.WriteLine($"Чи є 7 непарним? {isOddLambda(7)}");
        }

        // Методи для Task2
        static void ShowTime()
        {
            Console.WriteLine($"Поточний час: {DateTime.Now.ToString("HH:mm:ss")}");
        }

        static void ShowDate()
        {
            Console.WriteLine($"Поточна дата: {DateTime.Now.ToString("dd.MM.yyyy")}");
        }

        static void ShowDayOfWeek()
        {
            Console.WriteLine($"Поточний день тижня: {DateTime.Now.DayOfWeek}");
        }

        static double CalculateRectangleArea(double width, double height)
        {
            return width * height;
        }

        static double CalculateTriangleArea(double baseLength, double height, double unused = 0)
        {
            return 0.5 * baseLength * height;
        }
    }
}