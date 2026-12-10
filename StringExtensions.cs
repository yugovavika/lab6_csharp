namespace lab6;

/// <summary>Расширяющие методы для строк.</summary>
internal static class StringExtensions
{
    /// <summary>Проверяет, палиндром ли строка.</summary>
    /// <param name="text">Проверяемая строка.</param>
    /// <returns>True, если читается одинаково с обеих сторон.</returns>
    public static bool IsPalindrome(this string text)
    {
        int left = 0;
        int right = text.Length - 1;
        while (left < right)
        {
            if (text[left] != text[right])
            {
                return false;
            }

            left = left + 1;
            right = right - 1;
        }

        return true;
    }
}