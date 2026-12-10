using System;

namespace lab6;

/// <summary>Кот, умеющий мяукать один и несколько раз.</summary>
internal class Cat : IMeowable
{
    private string _name;

    /// <summary>Создаёт кота по имени.</summary>
    /// <param name="name">Имя кота.</param>
    public Cat(string name)
    {
        _name = Checked.Text(name);
    }

    /// <summary>Имя кота.</summary>
    public string Name
    {
        get
        {
            return _name;
        }

        set
        {
            _name = Checked.Text(value);
        }
    }

    /// <summary>Текстовая форма кота.</summary>
    /// <returns>Строка вида "кот: Имя".</returns>
    public override string ToString()
    {
        return $"кот: {Name}";
    }

    /// <summary>Одно мяуканье.</summary>
    public void meow()
    {
        Console.WriteLine($"{Name}: мяу!");
    }

    /// <summary>Мяуканье несколько раз подряд с дефисами.</summary>
    /// <param name="count">Сколько раз сказать "мяу".</param>
    public void meow(int count)
    {
        int times = Checked.Positive(count);
        string sound = string.Empty;
        int i = 0;
        for (i = 0; i < times; i++)
        {
            if (i > 0)
            {
                sound = sound + "-";
            }

            sound = sound + "мяу";
        }

        Console.WriteLine($"{Name}: {sound}!");
    }
}