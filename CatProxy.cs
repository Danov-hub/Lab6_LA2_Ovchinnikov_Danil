using System;
using System.Collections.Generic;
using System.Text;

namespace LB_6
{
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
}
