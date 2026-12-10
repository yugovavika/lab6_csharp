using System;

namespace lab6;

/// <summary>Обыкновенная дробь с перегруженными операциями.</summary>
internal class Fraction : ICloneable, IFractionValue
{
    private int _numerator;
    private int _denominator;

    /// <summary>Создаёт дробь и переносит минус в числитель.</summary>
    /// <param name="numerator">Числитель.</param>
    /// <param name="denominator">Знаменатель, не ноль.</param>
    public Fraction(int numerator, int denominator)
    {
        if (denominator == 0)
        {
            throw new ArgumentException(
                "Знаменатель не может быть нулём.");
        }

        _numerator = numerator;
        _denominator = denominator;
        Normalize();
    }

    /// <summary>Числитель дроби.</summary>
    public int Numerator
    {
        get
        {
            return _numerator;
        }
    }

    /// <summary>Знаменатель дроби, всегда положительный.</summary>
    public int Denominator
    {
        get
        {
            return _denominator;
        }
    }

    /// <summary>Переносит знак в числитель и сокращает дробь.</summary>
    private void Normalize()
    {
        if (_denominator < 0)
        {
            _numerator = -_numerator;
            _denominator = -_denominator;
        }

        int divisor = Gcd(
            Math.Abs(_numerator),
            _denominator);
        _numerator = _numerator / divisor;
        _denominator = _denominator / divisor;
    }

    /// <summary>Наибольший общий делитель (алгоритм Евклида).</summary>
    /// <param name="a">Первое число, неотрицательное.</param>
    /// <param name="b">Второе число, положительное.</param>
    /// <returns>НОД двух чисел.</returns>
    private static int Gcd(int a, int b)
    {
        int x = a;
        int y = b;
        while (y != 0)
        {
            int temp = y;
            y = x % y;
            x = temp;
        }

        return x == 0 ? 1 : x;
    }

    /// <summary>Строковая форма дроби.</summary>
    /// <returns>Строка вида "числитель/знаменатель".</returns>
    public override string ToString()
    {
        return $"{Numerator}/{Denominator}";
    }

    /// <summary>Вещественное значение дроби.</summary>
    /// <returns>Значение дроби.</returns>
    public double GetValue()
    {
        return (double)Numerator / Denominator;
    }

    /// <summary>Меняет числитель.</summary>
    /// <param name="value">Новый числитель.</param>
    public void SetNumerator(int value)
    {
        _numerator = value;
    }

    /// <summary>Меняет знаменатель с нормализацией знака.</summary>
    /// <param name="value">Новый знаменатель, не ноль.</param>
    public void SetDenominator(int value)
    {
        if (value == 0)
        {
            throw new ArgumentException(
                "Знаменатель не может быть нулём.");
        }

        _denominator = value;
        Normalize();
    }

    /// <summary>Сложение двух дробей.</summary>
    /// <param name="left">Первая дробь.</param>
    /// <param name="right">Вторая дробь.</param>
    /// <returns>Новая дробь-сумма.</returns>
    public static Fraction operator +(
        Fraction left,
        Fraction right)
    {
        return new Fraction(
            left.Numerator * right.Denominator +
                right.Numerator * left.Denominator,
            left.Denominator * right.Denominator);
    }

    /// <summary>Вычитание двух дробей.</summary>
    /// <param name="left">Уменьшаемое.</param>
    /// <param name="right">Вычитаемое.</param>
    /// <returns>Новая дробь-разность.</returns>
    public static Fraction operator -(
        Fraction left,
        Fraction right)
    {
        return new Fraction(
            left.Numerator * right.Denominator -
                right.Numerator * left.Denominator,
            left.Denominator * right.Denominator);
    }

    /// <summary>Умножение двух дробей.</summary>
    /// <param name="left">Первый множитель.</param>
    /// <param name="right">Второй множитель.</param>
    /// <returns>Новая дробь-произведение.</returns>
    public static Fraction operator *(
        Fraction left,
        Fraction right)
    {
        return new Fraction(
            left.Numerator * right.Numerator,
            left.Denominator * right.Denominator);
    }

    /// <summary>Деление двух дробей.</summary>
    /// <param name="left">Делимое.</param>
    /// <param name="right">Делитель, не нулевая дробь.</param>
    /// <returns>Новая дробь-частное.</returns>
    public static Fraction operator /(
        Fraction left,
        Fraction right)
    {
        if (right.Numerator == 0)
        {
            throw new ArgumentException(
                "Деление на нулевую дробь.");
        }

        return new Fraction(
            left.Numerator * right.Denominator,
            left.Denominator * right.Numerator);
    }

    /// <summary>Сложение дроби и целого числа.</summary>
    /// <param name="left">Дробь.</param>
    /// <param name="right">Целое число.</param>
    /// <returns>Новая дробь-сумма.</returns>
    public static Fraction operator +(
        Fraction left,
        int right)
    {
        return left + new Fraction(right, 1);
    }

    /// <summary>Сложение целого числа и дроби.</summary>
    /// <param name="left">Целое число.</param>
    /// <param name="right">Дробь.</param>
    /// <returns>Новая дробь-сумма.</returns>
    public static Fraction operator +(
        int left,
        Fraction right)
    {
        return new Fraction(left, 1) + right;
    }

    /// <summary>Вычитание целого числа из дроби.</summary>
    /// <param name="left">Дробь.</param>
    /// <param name="right">Целое число.</param>
    /// <returns>Новая дробь-разность.</returns>
    public static Fraction operator -(
        Fraction left,
        int right)
    {
        return left - new Fraction(right, 1);
    }

    /// <summary>Вычитание дроби из целого числа.</summary>
    /// <param name="left">Целое число.</param>
    /// <param name="right">Дробь.</param>
    /// <returns>Новая дробь-разность.</returns>
    public static Fraction operator -(
        int left,
        Fraction right)
    {
        return new Fraction(left, 1) - right;
    }

    /// <summary>Умножение дроби на целое число.</summary>
    /// <param name="left">Дробь.</param>
    /// <param name="right">Целое число.</param>
    /// <returns>Новая дробь-произведение.</returns>
    public static Fraction operator *(
        Fraction left,
        int right)
    {
        return left * new Fraction(right, 1);
    }

    /// <summary>Умножение целого числа на дробь.</summary>
    /// <param name="left">Целое число.</param>
    /// <param name="right">Дробь.</param>
    /// <returns>Новая дробь-произведение.</returns>
    public static Fraction operator *(
        int left,
        Fraction right)
    {
        return new Fraction(left, 1) * right;
    }

    /// <summary>Деление дроби на целое число.</summary>
    /// <param name="left">Дробь.</param>
    /// <param name="right">Целое число, не ноль.</param>
    /// <returns>Новая дробь-частное.</returns>
    public static Fraction operator /(
        Fraction left,
        int right)
    {
        return left / new Fraction(right, 1);
    }

    /// <summary>Деление целого числа на дробь.</summary>
    /// <param name="left">Целое число.</param>
    /// <param name="right">Дробь, не нулевая.</param>
    /// <returns>Новая дробь-частное.</returns>
    public static Fraction operator /(
        int left,
        Fraction right)
    {
        return new Fraction(left, 1) / right;
    }

    /// <summary>Сравнивает дроби по числителю и знаменателю.</summary>
    /// <param name="obj">Второй объект сравнения.</param>
    /// <returns>True, если поля совпадают.</returns>
    public override bool Equals(object obj)
    {
        Fraction? other = obj as Fraction;
        if (other is null)
        {
            return false;
        }

        return Numerator == other.Numerator &&
            Denominator == other.Denominator;
    }

    /// <summary>Код состояния дроби.</summary>
    /// <returns>Хеш-код по полям.</returns>
    public override int GetHashCode()
    {
        return HashCode.Combine(Numerator, Denominator);
    }

    /// <summary>Равенство дробей через Equals.</summary>
    /// <param name="left">Первая дробь.</param>
    /// <param name="right">Вторая дробь.</param>
    /// <returns>True, если дроби равны.</returns>
    public static bool operator ==(
        Fraction left,
        Fraction right)
    {
        return Equals(left, right);
    }

    /// <summary>Неравенство дробей через Equals.</summary>
    /// <param name="left">Первая дробь.</param>
    /// <param name="right">Вторая дробь.</param>
    /// <returns>True, если дроби разные.</returns>
    public static bool operator !=(
        Fraction left,
        Fraction right)
    {
        return !Equals(left, right);
    }

    /// <summary>Создаёт копию дроби.</summary>
    /// <returns>Новый объект с теми же полями.</returns>
    public object Clone()
    {
        return new Fraction(Numerator, Denominator);
    }
}