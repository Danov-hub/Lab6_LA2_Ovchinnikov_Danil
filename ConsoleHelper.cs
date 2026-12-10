using System;

namespace LB_6
{
    /// <summary>
    /// Вспомогательный класс для работы с консолью.
    /// </summary>
    public static class ConsoleHelper
    {
        /// <summary>
        /// Читает целое число с консоли с проверкой корректности ввода.
        /// </summary>
        /// <param name="promt">Текст приглашения к вводу.</param>
        /// <returns>Введенное целое число.</returns>
        public static int ReadInt(string promt)
        {
            Console.WriteLine(promt);
            string input = Console.ReadLine();
            int x = 0;
            while (true)
            {
                if (int.TryParse(input, out x))
                {
                    return x;
                }
                else
                {
                    Console.WriteLine("Ошибка ввода! " +
                        "Повторите ввод: ");
                    input = Console.ReadLine();
                }
            }
        }

        /// <summary>
        /// Читает натуральное число (положительное целое) с консоли.
        /// </summary>
        /// <param name="promt">Текст приглашения к вводу.</param>
        /// <returns>Введенное натуральное число.</returns>
        public static int NaturReadInt(string promt)
        {
            Console.WriteLine(promt);
            string input = Console.ReadLine();
            int x = 0;
            while (true)
            {
                if (int.TryParse(input, out x) && x > 0)
                {
                    return x;
                }
                else
                {
                    Console.WriteLine("Ошибка ввода!" +
                        " Повторите ввод: ");
                    input = Console.ReadLine();
                }
            }
        }
    }
}