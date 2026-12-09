using System;

namespace LB_6
{
    /// <summary>
    /// Класс, представляющий дробь.
    /// </summary>
    public class Fraction : ICloneable, IEquatable<Fraction>
    {
        private int _numerator;
        private int _denominator;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="Fraction"/>.
        /// </summary>
        /// <param name="numerator">Числитель.</param>
        /// <param name="denominator">Знаменатель.</param>
        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
            {
                throw new ArgumentException
                    ("Знаменатель не может быть равен " +
                    "нулю.", nameof(denominator));
            }

            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            _numerator = numerator;
            _denominator = denominator;
        }

        /// <summary>
        /// Возвращает строковое представление дроби.
        /// </summary>
        /// <returns>Строка вида "числитель/знаменатель".</returns>
        public override string ToString()
        {
            return _numerator + "/" + _denominator;
        }

        /// <summary>
        /// Оператор сложения двух дробей.
        /// </summary>
        public static Fraction operator +(Fraction a, Fraction b)
        {
            return new Fraction(a._numerator * b._denominator +
                b._numerator * a._denominator, a._denominator *
                b._denominator);
        }

        /// <summary>
        /// Оператор сложения дроби и целого числа.
        /// </summary>
        public static Fraction operator +(Fraction a, int b)
        {
            return a + new Fraction(b, 1);
        }

        /// <summary>
        /// Оператор вычитания двух дробей.
        /// </summary>
        public static Fraction operator -(Fraction a, Fraction b)
        {
            return new Fraction(a._numerator * b._denominator -
                b._numerator * a._denominator, a._denominator *
                b._denominator);
        }

        /// <summary>
        /// Оператор вычитания целого числа из дроби.
        /// </summary>
        public static Fraction operator -(Fraction a, int b)
        {
            return a - new Fraction(b, 1);
        }

        /// <summary>
        /// Оператор умножения двух дробей.
        /// </summary>
        public static Fraction operator *(Fraction a, Fraction b)
        {
            return new Fraction(a._numerator * b._numerator, 
                a._denominator * b._denominator);
        }

        /// <summary>
        /// Оператор умножения дроби на целое число.
        /// </summary>
        public static Fraction operator *(Fraction a, int b)
        {
            return new Fraction(a._numerator * b, 
                a._denominator);
        }

        /// <summary>
        /// Оператор деления двух дробей.
        /// </summary>
        public static Fraction operator /(Fraction a, Fraction b)
        {
            if (b._numerator == 0)
            {
                throw new DivideByZeroException
                    ("Деление на ноль невозможно.");
            }
            return new Fraction(a._numerator * b._denominator, 
                a._denominator * b._numerator);
        }

        /// <summary>
        /// Сравнивает текущую дробь с другой по состоянию.
        /// </summary>
        public bool Equals(Fraction other)
        {
            if (other == null)
            {
                return false;
            }
            return _numerator == other._numerator 
                && _denominator == other._denominator;
        }

        /// <summary>
        /// Сравнивает текущий объект с другим объектом.
        /// </summary>
        public override bool Equals(object obj)
        {
            return Equals(obj as Fraction);
        }

        /// <summary>
        /// Возвращает хэш-код дроби.
        /// </summary>
        public override int GetHashCode()
        {
            return HashCode.Combine(_numerator, _denominator);
        }

        /// <summary>
        /// Создает поверхностную копию дроби.
        /// </summary>
        public object Clone()
        {
            return new Fraction(_numerator, _denominator);
        }

        /// <summary>
        /// Возвращает вещественное значение дроби.
        /// </summary>
        public virtual double GetDecimalValue()
        {
            return (double)_numerator / _denominator;
        }

        /// <summary>
        /// Устанавливает числитель.
        /// </summary>
        public virtual void SetNumerator(int numerator)
        {
            _numerator = numerator;
        }

        /// <summary>
        /// Устанавливает знаменатель.
        /// </summary>
        public virtual void SetDenominator(int denominator)
        {
            if (denominator == 0)
            {
                throw new ArgumentException
                    ("Знаменатель не может быть равен нулю.");
            }
            if (denominator < 0)
            {
                _numerator = -_numerator;
                _denominator = -denominator;
            }
            else
            {
                _denominator = denominator;
            }
        }
    }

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