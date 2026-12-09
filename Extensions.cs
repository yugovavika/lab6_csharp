using lab6;
using System;
using System.Collections.Generic;

namespace lab6
{
    /// <summary>Расширяющие методы для строк.</summary>
    public static class StringExtensions
    {
        /// <summary>
        /// Проверяет, является ли строка палиндромом.
        /// Пробелы и регистр не учитываются, встроенные
        /// методы обработки строк не используются.
        /// </summary>
        /// <param name="value">Проверяемая строка.</param>
        /// <returns>true, если строка — палиндром.</returns>
        /// <exception cref="ArgumentNullException">
        /// Строка равна null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Строка пустая.
        /// </exception>
        public static bool IsPalindrome(this string value)
        {
            Checked.NotEmpty(value, nameof(value));
            int left = 0;
            int right = value.Length - 1;
            bool result = true;
            char leftChar = '\0';
            char rightChar = '\0';
            while (left < right)
            {
                while (left < right && value[left] == ' ')
                {
                    left = left + 1;
                }

                while (left < right && value[right] == ' ')
                {
                    right = right - 1;
                }

                if (left >= right)
                {
                    break;
                }

                leftChar = ToLowerManual(value[left]);
                rightChar = ToLowerManual(value[right]);
                if (leftChar != rightChar)
                {
                    result = false;
                    break;
                }

                left = left + 1;
                right = right - 1;
            }

            return result;
        }

        /// <summary>
        /// Переводит букву в нижний регистр вручную,
        /// без встроенных методов.
        /// </summary>
        /// <param name="symbol">Исходный символ.</param>
        /// <returns>Символ в нижнем регистре.</returns>
        private static char ToLowerManual(char symbol)
        {
            char result = symbol;
            if (symbol >= 'A' && symbol <= 'Z')
            {
                result = (char)(symbol + 32);
            }

            if (symbol >= 'А' && symbol <= 'Я')
            {
                result = (char)(symbol + 32);
            }

            if (symbol == 'Ё')
            {
                result = 'ё';
            }

            return result;
        }
    }

    /// <summary>Расширяющие методы для списков.</summary>
    public static class ListExtensions
    {
        /// <summary>Считает сумму чётных чисел списка.</summary>
        /// <param name="numbers">Список чисел.</param>
        /// <returns>Сумма чётных элементов.</returns>
        /// <exception cref="ArgumentNullException">
        /// Список равен null.
        /// </exception>
        public static int SumEven(this List<int> numbers)
        {
            Checked.NotNull(numbers, nameof(numbers));
            int sum = 0;
            int current = 0;
            int i = 0;
            for (i = 0; i < numbers.Count; i = i + 1)
            {
                current = numbers[i];
                if (current % 2 == 0)
                {
                    sum = checked(sum + current);
                }
            }

            return sum;
        }
    }
}
