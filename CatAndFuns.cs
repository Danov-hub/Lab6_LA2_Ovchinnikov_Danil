using System;
using System.Text;

namespace LB_6
{
    /// <summary>
    /// Интерфейс для объектов, способных мяукать.
    /// </summary>
    public interface IMewable
    {
        /// <summary>
        /// Издает звук мяуканья.
        /// </summary>
        void Meow();
    }

    /// <summary>
    /// Класс Кот. Изменять этот класс по условию задачи запрещено.
    /// </summary>
    public class Cat : IMewable
    {
        /// <summary>
        /// Имя кота.
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="Cat"/>.
        /// </summary>
        /// <param name="name">Имя кота.</param>
        public Cat(string name)
        {
            Name = name;
        }

        /// <summary>
        /// Возвращает строковое представление кота.
        /// </summary>
        /// <returns>Строка вида "кот: Имя".</returns>
        public override string ToString()
        {
            return "кот: " + Name;
        }

        /// <summary>
        /// Кот мяукает один раз.
        /// </summary>
        public void Meow()
        {
            Console.WriteLine(Name + ": мяу!");
        }

        /// <summary>
        /// Кот мяукает N раз.
        /// </summary>
        /// <param name="times">Количество мяуканий.</param>
        public void Meow(int times)
        {
            if (times <= 0)
            {
                return;
            }
            StringBuilder sb = new StringBuilder();
            int i = 0;
            for (i = 0; i < times; i++)
            {
                if (i > 0)
                {
                    sb.Append("-");
                }
                sb.Append("мяу");
            }
            Console.WriteLine(Name + ": " 
                + sb.ToString() + "!");
        }
    }

    /// <summary>
    /// Произвольный класс (Собака), реализующий интерфейс IMewable для демонстрации.
    /// </summary>
    public class Dog : IMewable
    {
        /// <summary>
        /// Собака издает звук (имитация мяуканья для теста).
        /// </summary>
        public void Meow()
        {
            Console.WriteLine("Собака: гав! (но я тоже умею мяукать по интерфейсу)");
        }
    }

    /// <summary>
    /// Класс-прокси для кота, который перехватывает вызовы мяуканья и считает их количество.
    /// </summary>
    public class CatProxy : IMewable
    {
        private readonly Cat _cat;

        /// <summary>
        /// Количество мяуканий, перехваченных прокси.
        /// </summary>
        public int MeowCount { get; private set; }

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="CatProxy"/>.
        /// </summary>
        /// <param name="cat">Объект кота.</param>
        public CatProxy(Cat cat)
        {
            _cat = cat ?? throw new ArgumentNullException
                (nameof(cat));
            MeowCount = 0;
        }

        /// <summary>
        /// Перехватывает мяуканье кота и увеличивает счетчик.
        /// </summary>
        public void Meow()
        {
            _cat.Meow();
            MeowCount++;
        }
    }

    /// <summary>
    /// Вспомогательный класс с методами для работы с мяукающими объектами.
    /// </summary>
    public static class Funs
    {
        /// <summary>
        /// Вызывает мяуканье у всех переданных объектов.
        /// </summary>
        /// <param name="meowables">Массив мяукающих объектов.</param>
        public static void MeowsCare(IMewable[] meowables)
        {
            int i = 0;
            for (i = 0; i < meowables.Length; i++)
            {
                meowables[i].Meow();
            }
        }
    }
}