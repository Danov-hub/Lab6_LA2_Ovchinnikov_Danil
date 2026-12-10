using LB_6;
using System;
using System.Collections.Generic;
using System.Text;

namespace LB_6
{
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
}
