namespace lab6;

/// <summary>Действия над наборами мяукающих объектов.</summary>
internal static class MeowFuns
{
    /// <summary>Мяукает каждым объектом набора по одному разу.</summary>
    /// <param name="items">Набор мяукающих объектов.</param>
    public static void MeowAll(IMeowable[] items)
    {
        foreach (IMeowable item in items)
        {
            item.meow();
        }
    }

    /// <summary>Мяукает объектом указанное число раз.</summary>
    /// <param name="item">Мяукающий объект.</param>
    /// <param name="times">Сколько раз мяукнуть.</param>
    public static void MeowAll(IMeowable item, int times)
    {
        int count = Checked.Positive(times);
        int i = 0;
        for (i = 0; i < count; i++)
        {
            item.meow();
        }
    }
}