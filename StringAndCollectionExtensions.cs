using System.Collections.Generic;

namespace LB_6
{
    /// <summary>
    /// Класс с расширяющими методами.
    /// </summary>
    public static class StringAndCollectionExtensions
    {
        /// <summary>
        /// Проверяет, является ли строка палиндромом (без использования встроенных методов).
        /// </summary>
        /// <param name="str">Проверяемая строка.</param>
        /// <returns>True, если строка является палиндромом, иначе False.</returns>
        public static bool IsPalindrome(this string str)
        {
            if (str == null || str.Length == 0)
            {
                return true;
            }

            int left = 0;
            int right = str.Length - 1;

            while (left < right)
            {
                if (str[left] != str[right])
                {
                    return false;
                }
                left++;
                right--;
            }
            return true;
        }

        /// <summary>
        /// Возвращает сумму только четных чисел в коллекции.
        /// </summary>
        /// <param name="list">Коллекция целых чисел.</param>
        /// <returns>Сумма четных чисел.</returns>
        public static int SumEven(this List<int> list)
        {
            int sum = 0;
            int i = 0;
            for (i = 0; i < list.Count; i++)
            {
                if (list[i] % 2 == 0)
                {
                    sum += list[i];
                }
            }
            return sum;
        }
    }
}