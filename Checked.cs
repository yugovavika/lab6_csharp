using System;

namespace lab6
{
    /// <summary>
    /// Проверка входных данных и безопасный ввод с консоли.
    /// </summary>
    public static class Checked
    {
        /// <summary>Проверяет ссылку на null.</summary>
        /// <param name="value">Проверяемое значение.</param>
        /// <param name="paramName">Имя параметра.</param>
        /// <exception cref="ArgumentNullException">
        /// Значение равно null.
        /// </exception>
        public static void NotNull(
            object value, string paramName)
        {
            if (value == null)
            {
                throw new ArgumentNullException(paramName);
            }
        }

        /// <summary>Проверяет строку на пустоту.</summary>
        /// <param name="value">Проверяемая строка.</param>
        /// <param name="paramName">Имя параметра.</param>
        /// <returns>Непустая строка.</returns>
        /// <exception cref="ArgumentException">
        /// Строка пустая или состоит из пробелов.
        /// </exception>
        public static string NotEmpty(
            string value, string paramName)
        {
            NotNull(value, paramName);
            if (value.Trim().Length == 0)
            {
                throw new ArgumentException(
                    "Строка не должна быть пустой.", paramName);
            }

            return value;
        }

        /// <summary>Проверяет, что число больше нуля.</summary>
        /// <param name="value">Проверяемое число.</param>
        /// <param name="paramName">Имя параметра.</param>
        /// <returns>Положительное число.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Число меньше единицы.
        /// </exception>
        public static int Positive(int value, string paramName)
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    paramName, "Число должно быть больше нуля.");
            }

            return value;
        }

        /// <summary>Проверяет, что число не равно нулю.</summary>
        /// <param name="value">Проверяемое число.</param>
        /// <param name="paramName">Имя параметра.</param>
        /// <returns>Ненулевое число.</returns>
        /// <exception cref="DivideByZeroException">
        /// Число равно нулю.
        /// </exception>
        public static int NotZero(int value, string paramName)
        {
            if (value == 0)
            {
                throw new DivideByZeroException(
                    "Значение не должно быть равно нулю.");
            }

            return value;
        }

        /// <summary>Проверяет диапазон числа.</summary>
        /// <param name="value">Проверяемое число.</param>
        /// <param name="min">Нижняя граница.</param>
        /// <param name="max">Верхняя граница.</param>
        /// <param name="paramName">Имя параметра.</param>
        /// <returns>Число из диапазона.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Число вне диапазона.
        /// </exception>
        public static int InRange(
            int value, int min, int max, string paramName)
        {
            if (value < min || value > max)
            {
                throw new ArgumentOutOfRangeException(
                    paramName, $"Допустимо от {min} до {max}.");
            }

            return value;
        }

        /// <summary>Читает целое число с консоли.</summary>
        /// <param name="prompt">Приглашение к вводу.</param>
        /// <returns>Введённое целое число.</returns>
        public static int ReadInt(string prompt)
        {
            string input = string.Empty;
            int result = 0;
            bool parsed = false;
            while (!parsed)
            {
                Console.Write(prompt);
                input = Console.ReadLine() ?? string.Empty;
                parsed = int.TryParse(input, out result);
                if (!parsed)
                {
                    Console.WriteLine(
                        "Ошибка: нужно целое число.");
                }
            }

            return result;
        }

        /// <summary>Читает непустую строку с консоли.</summary>
        /// <param name="prompt">Приглашение к вводу.</param>
        /// <returns>Введённая строка.</returns>
        public static string ReadText(string prompt)
        {
            string input = string.Empty;
            bool valid = false;
            while (!valid)
            {
                Console.Write(prompt);
                input = Console.ReadLine() ?? string.Empty;
                valid = input.Trim().Length > 0;
                if (!valid)
                {
                    Console.WriteLine(
                        "Ошибка: строка пустая.");
                }
            }

            return input;
        }

        /// <summary>
        /// Читает целое число в заданном диапазоне.
        /// </summary>
        /// <param name="prompt">Приглашение к вводу.</param>
        /// <param name="min">Нижняя граница.</param>
        /// <param name="max">Верхняя граница.</param>
        /// <returns>Число из диапазона.</returns>
        public static int ReadIntInRange(
            string prompt, int min, int max)
        {
            int result = 0;
            bool valid = false;
            while (!valid)
            {
                result = ReadInt(prompt);
                valid = result >= min && result <= max;
                if (!valid)
                {
                    Console.WriteLine(
                        $"Допустимо от {min} до {max}.");
                }
            }

            return result;
        }

        /// <summary>
        /// Читает целое число, отличное от нуля.
        /// </summary>
        /// <param name="prompt">Приглашение к вводу.</param>
        /// <returns>Ненулевое целое число.</returns>
        public static int ReadNotZeroInt(string prompt)
        {
            int result = 0;
            bool valid = false;
            while (!valid)
            {
                result = ReadInt(prompt);
                valid = result != 0;
                if (!valid)
                {
                    Console.WriteLine(
                        "Число не должно быть нулём.");
                }
            }

            return result;
        }
    }
}