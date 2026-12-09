using lab6;
using System;

namespace lab6
{
    /// <summary>Книга: название, автор и год издания.</summary>
    public class Book
    {
        private readonly string _title;
        private readonly string _author;
        private readonly int _year;

        /// <summary>Создаёт книгу.</summary>
        /// <param name="title">Название книги.</param>
        /// <param name="author">Автор книги.</param>
        /// <param name="year">Год издания.</param>
        /// <exception cref="ArgumentException">
        /// Название или автор пустые.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Год вне диапазона 0..2100.
        /// </exception>
        public Book(string title, string author, int year)
        {
            _title = Checked.NotEmpty(title, nameof(title));
            _author = Checked.NotEmpty(author, nameof(author));
            _year = Checked.InRange(
                year, 0, 2100, nameof(year));
        }

        /// <summary>Название книги.</summary>
        public string Title
        {
            get
            {
                return _title;
            }
        }

        /// <summary>Автор книги.</summary>
        public string Author
        {
            get
            {
                return _author;
            }
        }

        /// <summary>Год издания книги.</summary>
        public int Year
        {
            get
            {
                return _year;
            }
        }

        /// <summary>Текстовое представление книги.</summary>
        /// <returns>Строка с названием, 
        /// автором и годом.</returns>
        public override string ToString()
        {
            return $"«{_title}» — {_author}, {_year} г.";
        }
    }
}