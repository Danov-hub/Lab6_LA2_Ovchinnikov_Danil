using System;
using System.Collections.Generic;

namespace LB_6
{
    /// <summary>
    /// Главный класс программы, содержащий все задания лабораторной работы.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        public static void Main(string[] args)
        {
            Console.WriteLine("ЗАДАНИЕ 1. КАЛЬКУЛЯТОР ");
            RunTask1();

            Console.WriteLine("\nЗАДАНИЕ 2. РАСШИРЯЮЩИЕ МЕТОДЫ ");
            RunTask2();

            Console.WriteLine("\nЗАДАНИЕ 3. АНОНИМНЫЕ ТИПЫ ");
            RunTask3();

            Console.WriteLine("\nЗАДАНИЕ 4. КОТ ");
            RunTask4();

            Console.WriteLine("\nЗАДАНИЕ 5. ДРОБИ ");
            RunTask5();
        }

        /// <summary>
        /// Выполнение первого задания (Калькулятор).
        /// </summary>
        private static void RunTask1()
        {
            int a = ConsoleHelper.ReadInt
                ("Введите первое число (a): ");
            int b = ConsoleHelper.ReadInt
                ("Введите второе число (b): ");
            Calculator calc = new Calculator();
            int result = 0;

            MathOperation opAdd = calc.Add;
            MathOperation opSub = calc.Subtract;
            MathOperation opMul = calc.Multiply;

            result = calc.Calculate(a, b, opAdd);
            Console.WriteLine("Сложение: " + result);

            result = calc.Calculate(a, b, opSub);
            Console.WriteLine("Вычитание: " + result);

            result = calc.Calculate(a, b, opMul);
            Console.WriteLine("Умножение: " + result);
        }

        /// <summary>
        /// Выполнение второго задания (Расширяющие методы).
        /// </summary>
        private static void RunTask2()
        {
            Console.WriteLine("Введите строку для " +
                "проверки на палиндром: ");
            string input = Console.ReadLine();
            if (input == null)
            {
                input = string.Empty;
            }
            bool isPal = input.IsPalindrome();
            Console.WriteLine("Является ли " +
                "строка палиндромом? " + isPal);

            int count = ConsoleHelper.NaturReadInt
                ("Введите количество чисел в коллекции: ");
            List<int> numbers = new List<int>();
            int i = 0;
            int currentNumber = 0;

            for (i = 0; i < count; i++)
            {
                currentNumber = ConsoleHelper.ReadInt
                    ("Введите число #" + (i + 1) + ": ");
                numbers.Add(currentNumber);
            }

            int sumEven = numbers.SumEven();
            Console.WriteLine("Сумма четных " +
                "чисел в коллекции: " + sumEven);
        }

        /// <summary>
        /// Выполнение третьего задания (Анонимные типы).
        /// </summary>
        private static void RunTask3()
        {
            Console.WriteLine("--- Ввод информации о книге ---");
            Console.WriteLine("Введите название книги: ");
            string title = Console.ReadLine();
            if (title == null)
            {
                title = string.Empty;
            }

            Console.WriteLine("Введите автора книги: ");
            string author = Console.ReadLine();
            if (author == null)
            {
                author = string.Empty;
            }

            int year = ConsoleHelper.ReadInt
                ("Введите год издания: ");

            Book book = new Book();
            book.Title = title;
            book.Author = author;
            book.Year = year;

            var shortInfo = new { book.Title, book.Author };
            Console.WriteLine("Краткая информация о " +
                "книге: Title = " + shortInfo.Title + ", " +
                "Author = " + shortInfo.Author);

            Random random = new Random();
            var coordinates = new[]
            {
                new { X = random.Next(1, 100), 
                    Y = random.Next(1, 100) },
                new { X = random.Next(1, 100), 
                    Y = random.Next(1, 100) },
                new { X = random.Next(1, 100), 
                    Y = random.Next(1, 100) },
                new { X = random.Next(1, 100), 
                    Y = random.Next(1, 100) },
                new { X = random.Next(1, 100), 
                    Y = random.Next(1, 100) }
            };

            int i = 0;
            for (i = 0; i < coordinates.Length; i++)
            {
                Console.WriteLine("Координаты: X = " 
                    + coordinates[i].X + ", Y = " 
                    + coordinates[i].Y);
            }
        }

        /// <summary>
        /// Выполнение четвертого задания (Кот - Прокси).
        /// </summary>
        private static void RunTask4()
        {
            Console.WriteLine("Введите имя кота: ");
            string catName = Console.ReadLine();
            if (catName == null)
            {
                catName = "Барсик";
            }

            Cat cat = new Cat(catName);
            Console.WriteLine("Создан объект: " + cat.ToString());

            int singleMeowCount = ConsoleHelper.NaturReadInt
                ("Введите количество мяуканий " +
                "для первого вызова: ");
            Console.WriteLine(catName + " мяукает " 
                + singleMeowCount + " раз(а):");
            cat.Meow(singleMeowCount);

            int secondMeowCount = ConsoleHelper.NaturReadInt
                ("Введите количество " +
                "мяуканий для второго вызова: ");
            Console.WriteLine(catName + " мяукает " 
                + secondMeowCount + " раз(а):");
            cat.Meow(secondMeowCount);

            CatProxy catProxy = new CatProxy(cat);
            IMewable[] meowables = new IMewable[2];
            meowables[0] = catProxy;
            meowables[1] = new Dog();

            Console.WriteLine("Вызов мяуканья для всех" +
                " объектов через прокси...");
            Funs.MeowsCare(meowables);

            Console.WriteLine("Вывод: кот мяукал " + 
                catProxy.MeowCount + " раз(а).");
        }

        /// <summary>
        /// Выполнение пятого задания (Дроби - Декоратор).
        /// </summary>
        private static void RunTask5()
        {
            Console.WriteLine("--- Ввод первой дроби (f1) ---");
            int f1Num = ConsoleHelper.ReadInt
                ("Введите числитель f1: ");
            int f1Den = ConsoleHelper.NaturReadInt
                ("Введите знаменатель f1 (натуральное число): ");
            Fraction f1 = new Fraction(f1Num, f1Den);

            Console.WriteLine("--- Ввод второй дроби (f2) ---");
            int f2Num = ConsoleHelper.ReadInt
                ("Введите числитель f2: ");
            int f2Den = ConsoleHelper.NaturReadInt
                ("Введите знаменатель f2 (натуральное число): ");
            Fraction f2 = new Fraction(f2Num, f2Den);

            Console.WriteLine("--- Ввод третьей дроби (f3) ---");
            int f3Num = ConsoleHelper.ReadInt
                ("Введите числитель f3: ");
            int f3Den = ConsoleHelper.NaturReadInt
                ("Введите знаменатель f3 (натуральное число): ");
            Fraction f3 = new Fraction(f3Num, f3Den);

            int intMultiplier = ConsoleHelper.ReadInt
                ("Введите целое число для умножения f1: ");
            int intSubtrahend1 = ConsoleHelper.ReadInt
                ("Введите целое число для вычитания из f3: ");
            int intSubtrahend2 = ConsoleHelper.ReadInt
                ("Введите целое число для " +
                "вычитания в конце выражения: ");

            Fraction resAdd = f1 + f2;
            Console.WriteLine(f1.ToString() + " + " + 
                f2.ToString() + " = " + resAdd.ToString());

            Fraction resSub = f1 - f2;
            Console.WriteLine(f1.ToString() + " - " + 
                f2.ToString() + " = " + resSub.ToString());

            Fraction resMul = f1 * f2;
            Console.WriteLine(f1.ToString() + " * " + 
                f2.ToString() + " = " + resMul.ToString());

            Fraction resDiv = f1 / f2;
            Console.WriteLine(f1.ToString() + " / " + 
                f2.ToString() + " = " + resDiv.ToString());

            Fraction resMulInt = f1 * intMultiplier;
            Console.WriteLine(f1.ToString() + " * " + 
                intMultiplier + " = " + resMulInt.ToString());

            Fraction resSubInt = f3 - intSubtrahend1;
            Console.WriteLine(f3.ToString() + " - " + 
                intSubtrahend1 + " = " + resSubInt.ToString());

            Fraction resComplex = (f1 + f2) / f3 - intSubtrahend2;
            Console.WriteLine("(" + f1.ToString() + " + " + 
                f2.ToString() + ") / " + f3.ToString() + " - " +
                intSubtrahend2 + " = " + resComplex.ToString());

            Fraction clone = (Fraction)f1.Clone();
            Console.WriteLine("Клонирование: " + f1.ToString() +
                " == " + clone.ToString() + " ? " +
                f1.Equals(clone));

            Fraction decoratedFraction = new CachedFraction(f1);
            Console.WriteLine("Декоратор (вещественное " +
                "значение " + f1.ToString() + "): " +
                decoratedFraction.GetDecimalValue());
            Console.WriteLine("Введите новые значения для " +
                "декоратора (числитель и знаменатель): ");
            int newNum = ConsoleHelper.ReadInt
                ("Новый числитель: ");
            int newDen = ConsoleHelper.NaturReadInt
                ("Новый знаменатель: ");
            decoratedFraction.SetNumerator(newNum);
            decoratedFraction.SetDenominator(newDen);
            Console.WriteLine("Декоратор (вещественное значение "
                + newNum + "/" + newDen + "): " +
                decoratedFraction.GetDecimalValue());
        }
    }
}