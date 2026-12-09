using lab6;
using System;

namespace lab6
{
    /// <summary>
    /// Доступ к вещественному значению дроби,
    /// к её числителю и знаменателю.
    /// </summary>
    public interface IFraction
    {
        /// <summary>Вещественное значение дроби.</summary>
        /// <returns>Значение типа double.</returns>
        double GetValue();

        /// <summary>Устанавливает числитель дроби.</summary>
        /// <param name="numerator">Новый числитель.</param>
        void SetNumerator(int numerator);

        /// <summary>Устанавливает знаменатель дроби.</summary>
        /// <param name="denominator">Новый знаменатель.</param>
        void SetDenominator(int denominator);
    }

    /// <summary>
    /// Обыкновенная дробь. Знаменатель всегда
    /// положительный, дробь автоматически сокращается.
    /// </summary>
    public class Fraction : IFraction, ICloneable
    {
        private int _numerator;
        private int _denominator;

        /// <summary>Создаёт дробь.</summary>
        /// <param name="numerator">Числитель.</param>
        /// <param name="denominator">Знаменатель, не 0.</param>
        /// <exception cref="DivideByZeroException">
        /// Знаменатель равен нулю.
        /// </exception>
        public Fraction(int numerator, int denominator)
        {
            Checked.NotZero(denominator, nameof(denominator));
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

        /// <summary>Знаменатель дроби.</summary>
        public int Denominator
        {
            get
            {
                return _denominator;
            }
        }

        /// <summary>Вещественное значение дроби.</summary>
        /// <returns>Результат деления как double.</returns>
        public double GetValue()
        {
            return (double)_numerator / _denominator;
        }

        /// <summary>Устанавливает числитель.</summary>
        /// <param name="numerator">Новый числитель.</param>
        public void SetNumerator(int numerator)
        {
            _numerator = numerator;
            Normalize();
        }

        /// <summary>Устанавливает знаменатель.</summary>
        /// <param name="denominator">Новый знаменатель.</param>
        /// <exception cref="DivideByZeroException">
        /// Знаменатель равен нулю.
        /// </exception>
        public void SetDenominator(int denominator)
        {
            Checked.NotZero(denominator, nameof(denominator));
            _denominator = denominator;
            Normalize();
        }

        /// <summary>Строка вида «числитель/знаменатель».</summary>
        /// <returns>Текстовое представление дроби.</returns>
        public override string ToString()
        {
            return $"{_numerator}/{_denominator}";
        }

        /// <summary>Сравнение дробей по состоянию.</summary>
        /// <param name="obj">Другой объект.</param>
        /// <returns>true, если дроби равны.</returns>
        public override bool Equals(object obj)
        {
            bool result = false;
            if (obj is Fraction other)
            {
                result = _numerator == other._numerator
                    && _denominator == other._denominator;
            }

            return result;
        }

        /// <summary>Хеш-код по состоянию дроби.</summary>
        /// <returns>Хеш-код объекта.</returns>
        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + _numerator;
            hash = hash * 31 + _denominator;
            return hash;
        }

        /// <summary>Создаёт независимую копию дроби.</summary>
        /// <returns>Новая дробь с теми же значениями.</returns>
        public object Clone()
        {
            return new Fraction(_numerator, _denominator);
        }

        /// <summary>Сумма двух дробей.</summary>
        /// <param name="left">Первая дробь.</param>
        /// <param name="right">Вторая дробь.</param>
        /// <returns>Новая дробь — сумма.</returns>
        public static Fraction operator +(
            Fraction left, Fraction right)
        {
            Checked.NotNull(left, nameof(left));
            Checked.NotNull(right, nameof(right));
            int numerator = checked(
                left._numerator * right._denominator
                + right._numerator * left._denominator);
            int denominator = checked(
                left._denominator * right._denominator);
            return new Fraction(numerator, denominator);
        }

        /// <summary>Сумма дроби и целого числа.</summary>
        /// <param name="left">Дробь.</param>
        /// <param name="right">Целое число.</param>
        /// <returns>Новая дробь — сумма.</returns>
        public static Fraction operator +(
            Fraction left, int right)
        {
            Checked.NotNull(left, nameof(left));
            return left + new Fraction(right, 1);
        }

        /// <summary>Сумма целого числа и дроби.</summary>
        /// <param name="left">Целое число.</param>
        /// <param name="right">Дробь.</param>
        /// <returns>Новая дробь — сумма.</returns>
        public static Fraction operator +(
            int left, Fraction right)
        {
            Checked.NotNull(right, nameof(right));
            return new Fraction(left, 1) + right;
        }

        /// <summary>Разность двух дробей.</summary>
        /// <param name="left">Уменьшаемая дробь.</param>
        /// <param name="right">Вычитаемая дробь.</param>
        /// <returns>Новая дробь — разность.</returns>
        public static Fraction operator -(
            Fraction left, Fraction right)
        {
            Checked.NotNull(left, nameof(left));
            Checked.NotNull(right, nameof(right));
            int numerator = checked(
                left._numerator * right._denominator
                - right._numerator * left._denominator);
            int denominator = checked(
                left._denominator * right._denominator);
            return new Fraction(numerator, denominator);
        }

        /// <summary>Разность дроби и целого числа.</summary>
        /// <param name="left">Дробь.</param>
        /// <param name="right">Целое число.</param>
        /// <returns>Новая дробь — разность.</returns>
        public static Fraction operator -(
            Fraction left, int right)
        {
            Checked.NotNull(left, nameof(left));
            return left - new Fraction(right, 1);
        }

        /// <summary>Разность целого числа и дроби.</summary>
        /// <param name="left">Целое число.</param>
        /// <param name="right">Дробь.</param>
        /// <returns>Новая дробь — разность.</returns>
        public static Fraction operator -(
            int left, Fraction right)
        {
            Checked.NotNull(right, nameof(right));
            return new Fraction(left, 1) - right;
        }

        /// <summary>Произведение двух дробей.</summary>
        /// <param name="left">Первая дробь.</param>
        /// <param name="right">Вторая дробь.</param>
        /// <returns>Новая дробь — произведение.</returns>
        public static Fraction operator *(
            Fraction left, Fraction right)
        {
            Checked.NotNull(left, nameof(left));
            Checked.NotNull(right, nameof(right));
            int numerator = checked(
                left._numerator * right._numerator);
            int denominator = checked(
                left._denominator * right._denominator);
            return new Fraction(numerator, denominator);
        }

        /// <summary>Произведение дроби и целого числа.</summary>
        /// <param name="left">Дробь.</param>
        /// <param name="right">Целое число.</param>
        /// <returns>Новая дробь — произведение.</returns>
        public static Fraction operator *(
            Fraction left, int right)
        {
            Checked.NotNull(left, nameof(left));
            return left * new Fraction(right, 1);
        }

        /// <summary>Произведение целого числа и дроби.</summary>
        /// <param name="left">Целое число.</param>
        /// <param name="right">Дробь.</param>
        /// <returns>Новая дробь — произведение.</returns>
        public static Fraction operator *(
            int left, Fraction right)
        {
            Checked.NotNull(right, nameof(right));
            return new Fraction(left, 1) * right;
        }

        /// <summary>Частное двух дробей.</summary>
        /// <param name="left">Делимая дробь.</param>
        /// <param name="right">Делитель.</param>
        /// <returns>Новая дробь — частное.</returns>
        /// <exception cref="DivideByZeroException">
        /// Числитель делителя равен нулю.
        /// </exception>
        public static Fraction operator /(
            Fraction left, Fraction right)
        {
            Checked.NotNull(left, nameof(left));
            Checked.NotNull(right, nameof(right));
            Checked.NotZero(right._numerator, nameof(right));
            int numerator = checked(
                left._numerator * right._denominator);
            int denominator = checked(
                left._denominator * right._numerator);
            return new Fraction(numerator, denominator);
        }

        /// <summary>Частное дроби и целого числа.</summary>
        /// <param name="left">Дробь.</param>
        /// <param name="right">Целое число.</param>
        /// <returns>Новая дробь — частное.</returns>
        public static Fraction operator /(
            Fraction left, int right)
        {
            Checked.NotNull(left, nameof(left));
            return left / new Fraction(right, 1);
        }

        /// <summary>Частное целого числа и дроби.</summary>
        /// <param name="left">Целое число.</param>
        /// <param name="right">Дробь.</param>
        /// <returns>Новая дробь — частное.</returns>
        public static Fraction operator /(
            int left, Fraction right)
        {
            Checked.NotNull(right, nameof(right));
            return new Fraction(left, 1) / right;
        }

        /// <summary>
        /// Переносит знак в числитель и сокращает дробь.
        /// </summary>
        private void Normalize()
        {
            if (_denominator < 0)
            {
                _numerator = -_numerator;
                _denominator = -_denominator;
            }

            int divisor = Gcd(_numerator, _denominator);
            if (divisor > 1)
            {
                _numerator = _numerator / divisor;
                _denominator = _denominator / divisor;
            }
        }

        /// <summary>
        /// Наибольший общий делитель по алгоритму Евклида.
        /// </summary>
        /// <param name="a">Первое число.</param>
        /// <param name="b">Второе число.</param>
        /// <returns>НОД модулей чисел.</returns>
        private static int Gcd(int a, int b)
        {
            int x = Math.Abs(a);
            int y = Math.Abs(b);
            int rest = 0;
            while (y != 0)
            {
                rest = x % y;
                x = y;
                y = rest;
            }

            return x;
        }
    }

    /// <summary>
    /// Дробь с кэшированием вещественного значения.
    /// Кэш сбрасывается при изменении числителя
    /// или знаменателя.
    /// </summary>
    public class CachedFraction : IFraction
    {
        private readonly IFraction _source;
        private double _cachedValue;
        private bool _hasCache;

        /// <summary>Оборачивает исходную дробь.</summary>
        /// <param name="source">Исходная дробь.</param>
        /// <exception cref="ArgumentNullException">
        /// Дробь равна null.
        /// </exception>
        public CachedFraction(IFraction source)
        {
            Checked.NotNull(source, nameof(source));
            _source = source;
            _cachedValue = 0.0;
            _hasCache = false;
        }

        /// <summary>Признак того, что значение в кэше.</summary>
        public bool IsCached
        {
            get
            {
                return _hasCache;
            }
        }

        /// <summary>
        /// Возвращает значение из кэша или вычисляет его.
        /// </summary>
        /// <returns>Вещественное значение дроби.</returns>
        public double GetValue()
        {
            if (!_hasCache)
            {
                _cachedValue = _source.GetValue();
                _hasCache = true;
            }

            return _cachedValue;
        }

        /// <summary>Меняет числитель и сбрасывает кэш.</summary>
        /// <param name="numerator">Новый числитель.</param>
        public void SetNumerator(int numerator)
        {
            _source.SetNumerator(numerator);
            _hasCache = false;
        }

        /// <summary>Меняет знаменатель и сбрасывает кэш.</summary>
        /// <param name="denominator">Новый знаменатель.</param>
        /// <exception cref="DivideByZeroException">
        /// Знаменатель равен нулю.
        /// </exception>
        public void SetDenominator(int denominator)
        {
            Checked.NotZero(denominator, nameof(denominator));
            _source.SetDenominator(denominator);
            _hasCache = false;
        }

        /// <summary>Текстовое представление дроби.</summary>
        /// <returns>Строка вида «числитель/знаменатель».</returns>
        public override string ToString()
        {
            return _source.ToString();
        }
    }
}