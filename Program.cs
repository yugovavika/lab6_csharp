using lab6;

namespace lab6;

/// <summary>Меню выбора задания и демонстрация всех задач.</summary>
internal static class Program
{
    /// <summary>Точка входа: крутит меню выбора задания.</summary>
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        int choice = 0;
        bool isRunning = true;

        while (isRunning)
        {
            ShowMenu();
            choice = Checked.ReadInt("Номер задания: ", 0, 5);

            try
            {
                switch (choice)
                {
                    case 1:
                        Task1();
                        break;
                    case 2:
                        Task2();
                        break;
                    case 3:
                        Task3();
                        break;
                    case 4:
                        Task4();
                        break;
                    case 5:
                        Task5();
                        break;
                    case 0:
                        isRunning = false;
                        break;
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(
                    $"Ошибка: {exception.Message}");
            }

            if (isRunning)
            {
                Console.WriteLine(
                    "Нажмите Enter для продолжения.");
                Console.ReadLine();
            }
        }
    }

    /// <summary>Рисует меню выбора задания.</summary>
    private static void ShowMenu()
    {
        Console.Clear();
        Console.WriteLine("ЛАБОРАТОРНАЯ 6: ВЫБОР ЗАДАНИЯ");
        Console.WriteLine("1. Калькулятор (делегаты)");
        Console.WriteLine("2. Расширяющие методы");
        Console.WriteLine("3. Анонимные типы");
        Console.WriteLine("4. Кот и мяуканье");
        Console.WriteLine("5. Дроби");
        Console.WriteLine("0. Выход");
    }

    /// <summary>Задача 1: оба числа вводятся с клавиатуры.</summary>
    private static void Task1()
    {
        Console.WriteLine("=== Задача 1. Калькулятор ===");
        int a = Checked.ReadInt(
            "Первое число: ", int.MinValue, int.MaxValue);
        int b = Checked.ReadInt(
            "Второе число: ", int.MinValue, int.MaxValue);

        MathOperation add = Calculator.Add;
        MathOperation sub = Calculator.Subtract;
        MathOperation mul = Calculator.Multiply;

        Console.WriteLine($"{a} + {b} = {add(a, b)}");
        Console.WriteLine($"{a} - {b} = {sub(a, b)}");
        Console.WriteLine($"{a} * {b} = {mul(a, b)}");
        Console.WriteLine(
            $"Calculate(+): {Calculator.Calculate(a, b, add)}");
        Console.WriteLine(
            $"Calculate(-): {Calculator.Calculate(a, b, sub)}");
        Console.WriteLine(
            $"Calculate(*): {Calculator.Calculate(a, b, mul)}");
    }

    /// <summary>Задача 2: строка и список чисел с клавиатуры.</summary>
    private static void Task2()
    {
        Console.WriteLine("=== Задача 2. Расширения ===");
        string text = Checked.ReadText(
            "Строка для проверки на палиндром: ");
        if (text.IsPalindrome())
        {
            Console.WriteLine("Это палиндром.");
        }
        else
        {
            Console.WriteLine("Это не палиндром.");
        }

        int count = Checked.ReadInt(
            "Сколько чисел в списке: ", 1, 20);
        List<int> numbers = new List<int>();
        int i = 0;
        for (i = 0; i < count; i++)
        {
            numbers.Add(Checked.ReadInt(
                $"Число {i + 1}: ",
                int.MinValue,
                int.MaxValue));
        }

        Console.WriteLine(
            $"Сумма чётных: {numbers.SumEven()}");
    }

    /// <summary>Задача 3: книга вводится, координаты случайные.</summary>
    private static void Task3()
    {
        Console.WriteLine("=== Задача 3. Анонимные типы ===");
        string title = Checked.ReadText("Название книги: ");
        string author = Checked.ReadText("Автор книги: ");
        int year = Checked.ReadInt("Год издания: ", 0, 2100);

        Book book = new Book(title, author, year);
        var shortBook = new { book.Title, book.Author };
        Console.WriteLine(
            $"{shortBook.Title} — {shortBook.Author}");

        Random random = new Random();
        var points = Enumerable.Range(0, 5)
            .Select(i => new
            {
                X = random.Next(-50, 51),
                Y = random.Next(-50, 51)
            })
            .ToArray();

        int index = 0;
        for (index = 0; index < points.Length; index++)
        {
            Console.WriteLine(
                $"Точка {index + 1}: " +
                $"X = {points[index].X}, " +
                $"Y = {points[index].Y}");
        }
    }

    /// <summary>Задача 4: имена и количества вводятся.</summary>
    private static void Task4()
    {
        Console.WriteLine("=== Задача 4. Кот ===");
        string name = Checked.ReadText("Имя кота: ");
        int times = Checked.ReadInt(
            "Сколько раз мяукнуть подряд: ", 1, 10);

        Cat cat = new Cat(name);
        Console.WriteLine(cat);
        cat.meow();
        cat.meow(times);

        string second = Checked.ReadText("Имя второго кота: ");
        string parrotName = Checked.ReadText("Имя попугая: ");
        Cat other = new Cat(second);
        Parrot parrot = new Parrot(parrotName);
        IMeowable[] group = { cat, other, parrot };
        MeowFuns.MeowAll(group);

        int care = Checked.ReadInt(
            "Сколько раз мяукать под счётчиком: ", 1, 10);
        MeowCounter counter = new MeowCounter(cat);
        MeowFuns.MeowAll(counter, care);
        Console.WriteLine(
            $"кот мяукал {counter.Count} раз");
    }

    /// <summary>Задача 5: три дроби и числитель вводятся.</summary>
    private static void Task5()
    {
        Console.WriteLine(" Задача 5. Дроби ");
        Fraction f1 = ReadFraction("первой");
        Fraction f2 = ReadFraction("второй");
        Fraction f3 = ReadFraction("третьей");

        Console.WriteLine($"{f1} + {f2} = {f1 + f2}");
        Console.WriteLine($"{f1} - {f2} = {f1 - f2}");
        Console.WriteLine($"{f1} * {f2} = {f1 * f2}");
        Console.WriteLine($"{f1} / {f2} = {f1 / f2}");
        Console.WriteLine($"{f1} + 2 = {f1 + 2}");
        Console.WriteLine($"2 - {f1} = {2 - f1}");

        Fraction result = (f1 + f2) / f3 - 5;
        Console.WriteLine($"(f1 + f2) / f3 - 5 = {result}");

        Fraction copy = new Fraction(
            f1.Numerator, f1.Denominator);
        if (f1.Equals(copy))
        {
            Console.WriteLine("дроби равны");
        }
        else
        {
            Console.WriteLine("дроби разные");
        }

        Fraction clone = (Fraction)f1.Clone();
        clone.SetNumerator(clone.Numerator + 1);
        Console.WriteLine($"оригинал: {f1}, клон: {clone}");

        int newNum = Checked.ReadInt(
            "Новый числитель для кэша: ",
            int.MinValue,
            int.MaxValue);
        CachedFraction cached = new CachedFraction(f2);
        Console.WriteLine(
            $"значение до: {cached.GetValue():F4}");
        cached.SetNumerator(newNum);
        Console.WriteLine(
            $"значение после: {cached.GetValue():F4}");
    }

    /// <summary>Читает дробь с клавиатуры с проверками.</summary>
    /// <param name="label">Подпись дроби в приглашениях.</param>
    /// <returns>Введённая дробь.</returns>
    private static Fraction ReadFraction(string label)
    {
        Console.WriteLine($"Ввод {label} дроби:");
        int numerator = Checked.ReadInt(
            "Числитель: ", int.MinValue, int.MaxValue);
        int denominator = Checked.ReadNotZeroInt(
            "Знаменатель: ");
        return new Fraction(numerator, denominator);
    }
}