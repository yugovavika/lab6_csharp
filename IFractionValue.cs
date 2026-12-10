namespace lab6;

/// <summary>Доступ к значению дроби и её полям.</summary>
internal interface IFractionValue
{
    /// <summary>Вещественное значение дроби.</summary>
    /// <returns>Значение дроби.</returns>
    double GetValue();

    /// <summary>Устанавливает числитель.</summary>
    /// <param name="value">Новый числитель.</param>
    void SetNumerator(int value);

    /// <summary>Устанавливает знаменатель.</summary>
    /// <param name="value">Новый знаменатель, не ноль.</param>
    void SetDenominator(int value);
}