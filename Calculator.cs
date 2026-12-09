namespace LB_6
{
    /// <summary>
    /// Делегат для математических операций.
    /// </summary>
    /// <param name="a">Первое число.</param>
    /// <param name="b">Второе число.</param>
    /// <returns>Результат операции.</returns>
    public delegate int MathOperation(int a, int b);

    /// <summary>
    /// Класс Калькулятор.
    /// </summary>
    public class Calculator
    {
        /// <summary>
        /// Метод сложения.
        /// </summary>
        /// <param name="a">Первое число.</param>
        /// <param name="b">Второе число.</param>
        /// <returns>Сумма чисел.</returns>
        public int Add(int a, int b)
        {
            return a + b;
        }

        /// <summary>
        /// Метод вычитания.
        /// </summary>
        /// <param name="a">Первое число.</param>
        /// <param name="b">Второе число.</param>
        /// <returns>Разность чисел.</returns>
        public int Subtract(int a, int b)
        {
            return a - b;
        }

        /// <summary>
        /// Метод умножения.
        /// </summary>
        /// <param name="a">Первое число.</param>
        /// <param name="b">Второе число.</param>
        /// <returns>Произведение чисел.</returns>
        public int Multiply(int a, int b)
        {
            return a * b;
        }

        /// <summary>
        /// Метод, принимающий делегат в качестве параметра.
        /// </summary>
        /// <param name="a">Первое число.</param>
        /// <param name="b">Второе число.</param>
        /// <param name="operation">Делегат математической операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public int Calculate(int a, int b, MathOperation operation)
        {
            return operation(a, b);
        }
    }
}