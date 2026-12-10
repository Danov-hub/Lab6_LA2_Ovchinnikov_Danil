using System;
using System.Text;

namespace LB_6
{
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
}