namespace lab6;

/// <summary>Методы калькулятора и запуск операции.</summary>
internal static class Calculator
{
    /// <summary>Складывает два числа.</summary>
    /// <param name="a">Первое слагаемое.</param>
    /// <param name="b">Второе слагаемое.</param>
    /// <returns>Сумма.</returns>
    public static int Add(int a, int b)
    {
        return a + b;
    }

    /// <summary>Вычитает второе число из первого.</summary>
    /// <param name="a">Уменьшаемое.</param>
    /// <param name="b">Вычитаемое.</param>
    /// <returns>Разность.</returns>
    public static int Subtract(int a, int b)
    {
        return a - b;
    }

    /// <summary>Умножает два числа.</summary>
    /// <param name="a">Первый множитель.</param>
    /// <param name="b">Второй множитель.</param>
    /// <returns>Произведение.</returns>
    public static int Multiply(int a, int b)
    {
        return a * b;
    }

    /// <summary>Выполняет операцию, переданную делегатом.</summary>
    /// <param name="a">Первое число.</param>
    /// <param name="b">Второе число.</param>
    /// <param name="op">Делегат операции.</param>
    /// <returns>Результат вызова делегата.</returns>
    public static int Calculate(
        int a,
        int b,
        MathOperation op)
    {
        return op(a, b);
    }
}