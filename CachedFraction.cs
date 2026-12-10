using LB_6;
using System;
using System.Collections.Generic;
using System.Text;

namespace LB_6
{
    /// <summary>
    /// Декоратор для дроби, кэширующий вычисление вещественного значения.
    /// </summary>
    public class CachedFraction : Fraction
    {
        private readonly Fraction _fraction;
        private double _cachedValue;
        private bool _hasCache;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="CachedFraction"/>.
        /// </summary>
        /// <param name="fraction">Оборачиваемая дробь.</param>
        public CachedFraction(Fraction fraction) : base(1, 1)
        {
            _fraction = fraction;
            _cachedValue = 0.0;
            _hasCache = false;
        }

        /// <summary>
        /// Возвращает вещественное значение дроби с кэшированием.
        /// </summary>
        public override double GetDecimalValue()
        {
            if (!_hasCache)
            {
                _cachedValue = _fraction.GetDecimalValue();
                _hasCache = true;
            }
            return _cachedValue;
        }

        /// <summary>
        /// Устанавливает числитель и сбрасывает кэш.
        /// </summary>
        public override void SetNumerator(int numerator)
        {
            _fraction.SetNumerator(numerator);
            _hasCache = false;
        }

        /// <summary>
        /// Устанавливает знаменатель и сбрасывает кэш.
        /// </summary>
        public override void SetDenominator(int denominator)
        {
            _fraction.SetDenominator(denominator);
            _hasCache = false;
        }

        /// <summary>
        /// Возвращает строковое представление дроби.
        /// </summary>
        public override string ToString()
        {
            return _fraction.ToString();
        }
    }
}
