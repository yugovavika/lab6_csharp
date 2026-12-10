using System;

namespace lab6;

/// <summary>Проверки и ввод значений с клавиатуры.</summary>
internal static class Checked
{
    /// <summary>Читает целое число в диапазоне.</summary>
    /// <param name="prompt">Приглашение ко вводу.</param>
    /// <param name="min">Минимальное значение.</param>
    /// <param name="max">Максимальное значение.</param>
    /// <returns>Введённое число.</returns>
    public static int ReadInt(
        string prompt,
        int min,
        int max)
    {
        Console.WriteLine(prompt);
        string? input = Console.ReadLine();
        int x = 0;
        bool ok = int.TryParse(input, out x) &&
            x >= min && x <= max;
        while (!ok)
        {
            Console.WriteLine(
                $"Введите число от {min} до {max}: ");
            input = Console.ReadLine();
            ok = int.TryParse(input, out x) &&
                x >= min && x <= max;
        }

        return x;
    }

    /// <summary>Читает непустую строку.</summary>
    /// <param name="prompt">Приглашение ко вводу.</param>
    /// <returns>Введённая строка без пробелов по краям.</returns>
    public static string ReadText(string prompt)
    {
        Console.WriteLine(prompt);
        string? input = Console.ReadLine();
        string text = (input ?? string.Empty).Trim();
        while (text.Length == 0)
        {
            Console.WriteLine(
                "Строка не должна быть пустой: ");
            input = Console.ReadLine();
            text = (input ?? string.Empty).Trim();
        }

        return text;
    }

    /// <summary>Проверяет строку и обрезает пробелы.</summary>
    /// <param name="value">Проверяемая строка.</param>
    /// <returns>Строка без пробелов по краям.</returns>
    public static string Text(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                "Строка не может быть пустой.");
        }

        return value.Trim();
    }

    /// <summary>Проверяет, что число положительное.</summary>
    /// <param name="value">Проверяемое число.</param>
    /// <returns>То же число, если оно положительное.</returns>
    public static int Positive(int value)
    {
        if (value <= 0)
        {
            throw new ArgumentException(
                "Число должно быть положительным.");
        }

        return value;
    }

    /// <summary>Читает целое число, не равное нулю.</summary>
    /// <param name="prompt">Приглашение ко вводу.</param>
    /// <returns>Введённое ненулевое число.</returns>
    public static int ReadNotZeroInt(string prompt)
    {
        Console.WriteLine(prompt);
        string? input = Console.ReadLine();
        int x = 0;
        bool ok = int.TryParse(input, out x) && x != 0;
        while (!ok)
        {
            Console.WriteLine(
                "Введите целое число не равное нулю: ");
            input = Console.ReadLine();
            ok = int.TryParse(input, out x) && x != 0;
        }

        return x;
    }
}