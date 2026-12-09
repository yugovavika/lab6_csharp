using lab6;
using System;
using System.Text;

namespace lab6
{
    /// <summary>
    /// Умение мяукать. Сигнатура метода задана условием
    /// задачи, поэтому имя записано строчными буквами.
    /// </summary>
    public interface IMeowable
    {
        /// <summary>Выводит на экран одно мяуканье.</summary>
        void meow();
    }

    /// <summary>Кот с именем, умеющий мяукать.</summary>
    public class Cat : IMeowable
    {
        private readonly string _name;

        /// <summary>Создаёт кота с указанным именем.</summary>
        /// <param name="name">Имя кота.</param>
        /// <exception cref="ArgumentException">
        /// Имя пустое.
        /// </exception>
        public Cat(string name)
        {
            _name = Checked.NotEmpty(name, nameof(name));
        }

        /// <summary>Имя кота.</summary>
        public string Name
        {
            get
            {
                return _name;
            }
        }

        /// <summary>Текстовая форма вида «кот: Имя».</summary>
        /// <returns>Строка с именем кота.</returns>
        public override string ToString()
        {
            return $"кот: {_name}";
        }

        /// <summary>Мяукает один раз.</summary>
        public void meow()
        {
            Console.WriteLine($"{_name}: мяу!");
        }

        /// <summary>Мяукает указанное число раз.</summary>
        /// <param name="count">Количество мяуканий.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Количество меньше единицы.
        /// </exception>
        public void meow(int count)
        {
            Checked.Positive(count, nameof(count));
            StringBuilder text = new StringBuilder();
            text.Append(_name);
            text.Append(": ");
            int i = 0;
            for (i = 0; i < count; i = i + 1)
            {
                if (i > 0)
                {
                    text.Append('-');
                }

                text.Append("мяу");
            }

            text.Append('!');
            Console.WriteLine(text.ToString());
        }
    }

    /// <summary>Робот, который тоже умеет мяукать.</summary>
    public class MeowingRobot : IMeowable
    {
        private readonly string _model;

        /// <summary>Создаёт робота.</summary>
        /// <param name="model">Модель робота.</param>
        /// <exception cref="ArgumentException">
        /// Модель не указана.
        /// </exception>
        public MeowingRobot(string model)
        {
            _model = Checked.NotEmpty(model, nameof(model));
        }

        /// <summary>Модель робота.</summary>
        public string Model
        {
            get
            {
                return _model;
            }
        }

        /// <summary>Текстовая форма вида «робот: Модель».</summary>
        /// <returns>Строка с моделью робота.</returns>
        public override string ToString()
        {
            return $"робот: {_model}";
        }

        /// <summary>Выводит мяуканье робота.</summary>
        public void meow()
        {
            Console.WriteLine($"{_model}: мяу!");
        }
    }

    /// <summary>
    /// Декоратор: подсчитывает мяукания обёрнутого
    /// объекта. Исходный класс кота не изменяется.
    /// </summary>
    public class CountingMeowable : IMeowable
    {
        private readonly IMeowable _target;
        private int _count;

        /// <summary>Оборачивает мяукающий объект.</summary>
        /// <param name="target">Обёрнутый объект.</param>
        /// <exception cref="ArgumentNullException">
        /// Объект равен null.
        /// </exception>
        public CountingMeowable(IMeowable target)
        {
            Checked.NotNull(target, nameof(target));
            _target = target;
            _count = 0;
        }

        /// <summary>Количество выполненных мяуканий.</summary>
        public int Count
        {
            get
            {
                return _count;
            }
        }

        /// <summary>Мяукает и увеличивает счётчик.</summary>
        public void meow()
        {
            _count = _count + 1;
            _target.meow();
        }

        /// <summary>Описание обёрнутого объекта.</summary>
        /// <returns>Строка с объектом и счётчиком.</returns>
        public override string ToString()
        {
            return $"{_target} (мяуканий: {_count})";
        }
    }

    /// <summary>Работа с набором мяукающих объектов.</summary>
    public static class MeowGroup
    {
        /// <summary>Каждый объект мяукает один раз.</summary>
        /// <param name="meowables">Мяукающие объекты.</param>
        /// <exception cref="ArgumentNullException">
        /// Массив равен null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Массив пуст или содержит null.
        /// </exception>
        public static void MeowAll(params IMeowable[] meowables)
        {
            Checked.NotNull(meowables, nameof(meowables));
            if (meowables.Length == 0)
            {
                throw new ArgumentException(
                    "Нужен хотя бы один объект.",
                    nameof(meowables));
            }

            int i = 0;
            IMeowable current = meowables[0];
            for (i = 0; i < meowables.Length; i = i + 1)
            {
                current = meowables[i];
                Checked.NotNull(current, nameof(meowables));
                current.meow();
            }
        }
    
        public static void MeowAll(
            int times, params IMeowable[] meowables)
        {
            Checked.NotNull(meowables, nameof(meowables));
            Checked.Positive(times, nameof(times));
            if (meowables.Length == 0)
            {
                throw new ArgumentException(
                    "Нужен хотя бы один объект.",
                    nameof(meowables));
            }

            int i = 0;
            int j = 0;
            IMeowable current = meowables[0];
            for (i = 0; i < meowables.Length; i = i + 1)
            {
                current = meowables[i];
                Checked.NotNull(current, nameof(meowables));
                for (j = 0; j < times; j = j + 1)
                {
                    current.meow();
                }
            }
        }
    }
}