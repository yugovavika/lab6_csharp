namespace lab6;

/// <summary>Дробь, кэширующая вещественное значение.</summary>
internal class CachedFraction : IFractionValue
{
    private Fraction _inner;
    private double _cache;
    private bool _hasCache;

    /// <summary>Оборачивает дробь кэшем.</summary>
    /// <param name="inner">Исходная дробь.</param>
    public CachedFraction(Fraction inner)
    {
        _inner = inner;
        _cache = 0;
        _hasCache = false;
    }

    /// <summary>Значение из кэша или вычисленное заново.</summary>
    /// <returns>Вещественное значение дроби.</returns>
    public double GetValue()
    {
        if (!_hasCache)
        {
            _cache = _inner.GetValue();
            _hasCache = true;
        }

        return _cache;
    }

    /// <summary>Меняет числитель и сбрасывает кэш.</summary>
    /// <param name="value">Новый числитель.</param>
    public void SetNumerator(int value)
    {
        _inner.SetNumerator(value);
        _hasCache = false;
    }

    /// <summary>Меняет знаменатель и сбрасывает кэш.</summary>
    /// <param name="value">Новый знаменатель.</param>
    public void SetDenominator(int value)
    {
        _inner.SetDenominator(value);
        _hasCache = false;
    }

    /// <summary>Строковая форма внутренней дроби.</summary>
    /// <returns>Строка вида "числитель/знаменатель".</returns>
    public override string ToString()
    {
        return _inner.ToString();
    }
}