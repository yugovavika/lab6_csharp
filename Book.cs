namespace lab6;

/// <summary>Книга для задачи об анонимных типах.</summary>
internal class Book
{
    private string _title;
    private string _author;
    private int _year;

    /// <summary>Создаёт книгу.</summary>
    /// <param name="title">Название.</param>
    /// <param name="author">Автор.</param>
    /// <param name="year">Год издания.</param>
    public Book(string title, string author, int year)
    {
        _title = Checked.Text(title);
        _author = Checked.Text(author);
        _year = Checked.Positive(year);
    }

    /// <summary>Название книги.</summary>
    public string Title
    {
        get
        {
            return _title;
        }

        set
        {
            _title = Checked.Text(value);
        }
    }

    /// <summary>Автор книги.</summary>
    public string Author
    {
        get
        {
            return _author;
        }

        set
        {
            _author = Checked.Text(value);
        }
    }

    /// <summary>Год издания.</summary>
    public int Year
    {
        get
        {
            return _year;
        }

        set
        {
            _year = Checked.Positive(value);
        }
    }

    /// <summary>Текстовое представление книги.</summary>
    /// <returns>Строка вида "название, автор, год".</returns>
    public override string ToString()
    {
        return $"{Title}, {Author}, {Year}";
    }
}