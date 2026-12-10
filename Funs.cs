using LB_6;
using System;
using System.Collections.Generic;
using System.Text;

namespace LB_6
{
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
