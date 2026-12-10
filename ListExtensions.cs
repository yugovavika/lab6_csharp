using System.Collections.Generic;

namespace lab6;

/// <summary>Расширяющие методы для списка целых.</summary>
internal static class ListExtensions
{
    /// <summary>Суммирует только чётные элементы.</summary>
    /// <param name="items">Список чисел.</param>
    /// <returns>Сумма чётных чисел.</returns>
    public static int SumEven(this List<int> items)
    {
        int sum = 0;
        foreach (int item in items)
        {
            if (item % 2 == 0)
            {
                sum = sum + item;
            }
        }

        return sum;
    }
}