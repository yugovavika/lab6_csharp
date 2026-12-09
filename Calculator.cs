using lab6;
using System;

namespace lab6
{
    /// <summary>
    /// Делегат арифметической операции над двумя числами.
    /// </summary>
    /// <param name="a">Первый операнд.</param>
    /// <param name="b">Второй операнд.</param>
    /// <returns>Результат операции.</returns>
    public delegate int MathOperation(int a, int b);

    /// <summary>
    /// Арифметические методы и вызов переданной операции.
    /// </summary>
    public static class Calculator
    {
        /// <summary>Складывает два числа.</summary>
        /// <param name="a">Первое слагаемое.</param>
        /// <param name="b">Второе слагаемое.</param>
        /// <returns>Сумма чисел.</returns>
        public static int Add(int a, int b)
        {
            return checked(a + b);
        }

        /// <summary>Вычитает второе число из первого.</summary>
        /// <param name="a">Уменьшаемое.</param>
        /// <param name="b">Вычитаемое.</param>
        /// <returns>Разность чисел.</returns>
        public static int Subtract(int a, int b)
        {
            return checked(a - b);
        }

        /// <summary>Умножает два числа.</summary>
        /// <param name="a">Первый множитель.</param>
        /// <param name="b">Второй множитель.</param>
        /// <returns>Произведение чисел.</returns>
        public static int Multiply(int a, int b)
        {
            return checked(a * b);
        }

        /// <summary>Применяет переданную операцию.</summary>
        /// <param name="a">Первый операнд.</param>
        /// <param name="b">Второй операнд.</param>
        /// <param name="op">Делегат операции.</param>
        /// <returns>Результат операции.</returns>
        /// <exception cref="ArgumentNullException">
        /// Делегат равен null.
        /// </exception>
        public static int Calculate(
            int a, int b, MathOperation op)
        {
            Checked.NotNull(op, nameof(op));
            return op(a, b);
        }
    }
}