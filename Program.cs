using lab6;
using System;
using System.Collections.Generic;
using System.Text;

namespace lab6
{
    /// <summary>
    /// Точка входа: меню выбора задания и демонстрации.
    /// </summary>
    public static class Program
    {
        /// <summary>Запускает меню лабораторной работы.</summary>
        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;
            int choice = 0;
            while (running)
            {
                ShowMenu();
                choice = Checked.ReadInt("Ваш выбор: ");
                running = RunChoice(choice);
                if (running)
                {
                    Console.WriteLine();
                    Console.Write("Нажмите Enter");
                    Console.ReadLine();
                }
            }

            Console.WriteLine("Работа завершена.");
        }

        /// <summary>Выводит список заданий на экран.</summary>
        private static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("1 - Калькулятор (делегаты)");
            Console.WriteLine("2 - Расширяющие методы");
            Console.WriteLine("3 - Анонимные типы");
            Console.WriteLine("4 - Кот и мяуканье");
            Console.WriteLine("5 - Дроби");
            Console.WriteLine("6 - Все задания сразу");
            Console.WriteLine("0 - Выход");
        }

        /// <summary>
        /// Выполняет выбранный пункт меню с обработкой ошибок.
        /// </summary>
        /// <param name="choice">Номер пункта меню.</param>
        /// <returns>false, если выбран выход.</returns>
        private static bool RunChoice(int choice)
        {
            bool running = true;
            try
            {
                switch (choice)
                {
                    case 1:
                        ShowTask1();
                        break;
                    case 2:
                        ShowTask2();
                        break;
                    case 3:
                        ShowTask3();
                        break;
                    case 4:
                        ShowTask4();
                        break;
                    case 5:
                        ShowTask5();
                        break;
                    case 6:
                        RunAllTasks();
                        break;
                    case 0:
                        running = false;
                        break;
                    default:
                        Console.WriteLine(
                            "Нужно число от 0 до 6.");
                        break;
                }
            }
            catch (ArgumentException error)
            {
                Console.WriteLine(
                    $"Ошибка данных: {error.Message}");
            }
            catch (DivideByZeroException error)
            {
                Console.WriteLine(
                    $"Деление на ноль: {error.Message}");
            }
            catch (OverflowException error)
            {
                Console.WriteLine(
                    $"Переполнение: {error.Message}");
            }

            return running;
        }

        /// <summary>Выполняет демонстрации всех заданий.</summary>
        private static void RunAllTasks()
        {
            ShowTask1();
            ShowTask2();
            ShowTask3();
            ShowTask4();
            ShowTask5();
        }

        /// <summary>Задание 1: делегаты и калькулятор.</summary>
        private static void ShowTask1()
        {
            int a = Checked.ReadInt("Введите первое число: ");
            int b = Checked.ReadInt("Введите второе число: ");

            // Экземпляры делегата для каждого метода.
            MathOperation add = Calculator.Add;
            MathOperation subtract = Calculator.Subtract;
            MathOperation multiply = Calculator.Multiply;
            Console.WriteLine($"Сложение: {add(a, b)}");
            Console.WriteLine($"Вычитание: {subtract(a, b)}");
            Console.WriteLine($"Умножение: {multiply(a, b)}");

            // Делегат передаётся как параметр.
            int sum = Calculator.Calculate(a, b, add);
            int diff = Calculator.Calculate(a, b, subtract);
            int product = Calculator.Calculate(a, b, multiply);
            Console.WriteLine($"Calculate(+): {sum}");
            Console.WriteLine($"Calculate(-): {diff}");
            Console.WriteLine($"Calculate(*): {product}");
        }


        /// <summary>Задание 2: расширяющие методы.</summary>
        private static void ShowTask2()
        {
            string text = Checked.ReadText("Введите строку: ");
            bool isPalindrome = text.IsPalindrome();
            Console.WriteLine($"Палиндром: {isPalindrome}");

            string sample = "А роза упала на лапу Азора";
            bool sampleResult = sample.IsPalindrome();
            Console.WriteLine($"«{sample}»");
            Console.WriteLine($"Палиндром: {sampleResult}");

            // Список чисел вводит пользователь.
            int count = Checked.ReadIntInRange(
                "Сколько чисел в списке: ", 1, 50);
            List<int> numbers = new List<int>();
            int value = 0;
            int i = 0;
            for (i = 0; i < count; i = i + 1)
            {
                value = Checked.ReadInt($"Число {i + 1}: ");
                numbers.Add(value);
            }

            int evenSum = numbers.SumEven();
            Console.WriteLine($"Сумма чётных: {evenSum}");
        }

        /// <summary>Задание 3: анонимные типы.</summary>
        private static void ShowTask3()
        {

            // Данные книги вводит пользователь.
            string title = Checked.ReadText(
                "Название книги: ");
            string author = Checked.ReadText("Автор книги: ");
            int year = Checked.ReadIntInRange(
                "Год издания: ", 0, 2100);
            Book book = new Book(title, author, year);
            Console.WriteLine(book);

            // Анонимный тип только из названия и автора.
            var shortBook = new { book.Title, book.Author };
            Console.WriteLine(
                $"Анонимный объект: {shortBook.Title}, "
                + shortBook.Author);

            // Массив из пяти анонимных координат.
            Random random = new Random();
            var points = new[]
            {
                new { X = random.Next(-50, 51),
                      Y = random.Next(-50, 51) },
                new { X = random.Next(-50, 51),
                      Y = random.Next(-50, 51) },
                new { X = random.Next(-50, 51),
                      Y = random.Next(-50, 51) },
                new { X = random.Next(-50, 51),
                      Y = random.Next(-50, 51) },
                new { X = random.Next(-50, 51),
                      Y = random.Next(-50, 51) }
            };
            int i = 0;
            for (i = 0; i < points.Length; i = i + 1)
            {
                Console.WriteLine(
                    $"Точка {i + 1}: X = {points[i].X}, "
                    + $"Y = {points[i].Y}");
            }
        }

        /// <summary>Задание 4: кот и мяукающие объекты.</summary>
        private static void ShowTask4()
        {

            // Кот по условию задачи.
            Cat barsik = new Cat("Барсик");
            Console.WriteLine(barsik);
            barsik.meow();
            barsik.meow(3);

            // Кот, которого вводит пользователь.
            string catName = Checked.ReadText(
                "Имя вашего кота: ");
            Cat userCat = new Cat(catName);
            int meowCount = Checked.ReadIntInRange(
                "Сколько раз мяукнуть: ", 1, 20);
            Console.WriteLine(userCat);
            userCat.meow(meowCount);

            // В метод передаются коты и другой класс.
            Cat murka = new Cat("Мурка");
            MeowingRobot robot = new MeowingRobot("R2D2");
            MeowGroup.MeowAll(barsik, userCat, murka, robot);

            // Кот только мяукает, считает обёртка.
            CountingMeowable counter =
                new CountingMeowable(userCat);
            Random random = new Random();
            int calls = random.Next(1, 6);
            int i = 0;
            for (i = 0; i < calls; i = i + 1)
            {
                MeowGroup.MeowAll(counter, murka);
            }

            Console.WriteLine(
                $"{userCat.Name} мяукал раз: {counter.Count}");
            Console.WriteLine(counter);
        }

        /// <summary>Задание 5: дроби.</summary>
        private static void ShowTask5()
        {
            // Дроби и целое число вводит пользователь.
            Fraction f1 = ReadFraction("f1");
            Fraction f2 = ReadFraction("f2");
            Fraction f3 = ReadFraction("f3");
            int number = Checked.ReadInt("Целое число: ");
            Console.WriteLine(
                $"f1 = {f1}, f2 = {f2}, f3 = {f3}");

            // Операции с дробями и целым числом.
            Console.WriteLine($"{f1} + {f2} = {f1 + f2}");
            Console.WriteLine($"{f1} - {f2} = {f1 - f2}");
            Console.WriteLine($"{f1} * {f2} = {f1 * f2}");
            Console.WriteLine(
                $"{f1} + {number} = {f1 + number}");
            Console.WriteLine(
                $"{f1} - {number} = {f1 - number}");
            Console.WriteLine(
                $"{f1} * {number} = {f1 * number}");
            Console.WriteLine(
                $"{number} + {f1} = {number + f1}");
            Console.WriteLine(
                $"{number} - {f1} = {number - f1}");
            Console.WriteLine(
                $"{number} * {f1} = {number * f1}");

            // Деление: числитель может оказаться нулём.
            try
            {
                Console.WriteLine($"{f1} / {f2} = {f1 / f2}");
                Console.WriteLine(
                    $"{f1} / {number} = {f1 / number}");
                Console.WriteLine(
                    $"{number} / {f1} = {number / f1}");
                Fraction expression = (f1 + f2) / f3 - 5;
                Console.WriteLine(
                    $"(f1 + f2) / f3 - 5 = {expression}");
            }
            catch (DivideByZeroException error)
            {
                Console.WriteLine(
                    $"Ошибка деления: {error.Message}");
            }

            // Клонирование и сравнение по состоянию.
            Fraction clone = (Fraction)f1.Clone();
            bool equalBefore = f1.Equals(clone);
            Console.WriteLine($"Клон: {clone}");
            Console.WriteLine($"Равны: {equalBefore}");
            clone.SetNumerator(clone.Numerator + 1);
            bool equalAfter = f1.Equals(clone);
            Console.WriteLine(
                $"Клон изменён: {clone}, оригинал: {f1}");
            Console.WriteLine($"Равны: {equalAfter}");

            // Кэширующая версия дроби.
            CachedFraction cached = new CachedFraction(f1);
            Console.WriteLine($"Кэш есть: {cached.IsCached}");
            double first = cached.GetValue();
            Console.WriteLine($"Значение: {first}");
            Console.WriteLine($"Кэш есть: {cached.IsCached}");
            double second = cached.GetValue();
            Console.WriteLine($"Из кэша: {second}");
            int newNumerator = Checked.ReadInt(
                "Новый числитель: ");
            cached.SetNumerator(newNumerator);
            Console.WriteLine($"Кэш есть: {cached.IsCached}");
            double third = cached.GetValue();
            Console.WriteLine($"Пересчитано: {third}");
            int newDenominator = Checked.ReadNotZeroInt(
                "Новый знаменатель: ");
            cached.SetDenominator(newDenominator);
            double fourth = cached.GetValue();
            Console.WriteLine(
                $"После смены знаменателя: {fourth}");
            Console.WriteLine(cached);
        }

        /// <summary>Читает дробь с консоли.</summary>
        /// <param name="name">Обозначение дроби.</param>
        /// <returns>Введённая дробь.</returns>
        private static Fraction ReadFraction(string name)
        {
            Console.WriteLine($"Дробь {name}:");
            int numerator = Checked.ReadInt("  числитель: ");
            int denominator = Checked.ReadNotZeroInt(
                "  знаменатель: ");
            return new Fraction(numerator, denominator);
        }
    }
}