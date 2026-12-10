namespace lab6;

/// <summary>Обёртка, считающая мяуканья, не меняя кота.</summary>
internal class MeowCounter : IMeowable
{
    private IMeowable _inner;
    private int _count;

    /// <summary>Оборачивает мяукающий объект.</summary>
    /// <param name="inner">Обёртываемый объект.</param>
    public MeowCounter(IMeowable inner)
    {
        _inner = inner;
        _count = 0;
    }

    /// <summary>Сколько мяукань прошло через обёртку.</summary>
    public int Count
    {
        get
        {
            return _count;
        }
    }

    /// <summary>Считает мяуканье и передаёт его внутрь.</summary>
    public void meow()
    {
        _count = _count + 1;
        _inner.meow();
    }
}