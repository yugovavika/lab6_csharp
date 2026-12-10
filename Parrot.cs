using lab6;
using System;

namespace lab6;

/// <summary>Попугай, подражающий мяуканью кота.</summary>
internal class Parrot : IMeowable
{
    private string _name;

    /// <summary>Создаёт попугая по имени.</summary>
    /// <param name="name">Имя попугая.</param>
    public Parrot(string name)
    {
        _name = Checked.Text(name);
    }

    /// <summary>Имя попугая.</summary>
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

    /// <summary>Попугай мяукает на свой манер.</summary>
    public void meow()
    {
        Console.WriteLine($"{Name}: мяу (подражает)!");
    }
}