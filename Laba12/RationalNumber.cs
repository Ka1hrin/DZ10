using System;

namespace Laba12
{
    internal class RationalNumber
    {
        public int Numerator {  get; set; }
        private int _denominator;

        public RationalNumber(int numerator, int denominator)
        {
            Numerator = numerator;
            Denominator = denominator;
            Simplify();
        }

        public int Denominator
        {
            get { return _denominator; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Знаменатель должен быть натуральным числом!");

                _denominator = value;
            }
        }
        #region Сокращение дроби, если возможно 
        /// <summary>
        /// Метод для сокращения дроби
        /// </summary>
        private void Simplify()
        {
            int gcd = GCD(Math.Abs(Numerator), Denominator);
            Numerator /= gcd;
            Denominator /= gcd;
        }
        /// <summary>
        /// Нахождение наибольшего общего делителя (Алгоритм Евклида)
        /// </summary>
        private static int GCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }
        #endregion
        #region Переопределение операторов 
        public static bool operator ==(RationalNumber num1, RationalNumber num2)
        {
            if (ReferenceEquals(num1, num2))
                return true;
            if (ReferenceEquals(num1, null) || ReferenceEquals(num2, null)) 
                return false;

            return num1.Numerator == num2.Numerator && num1.Denominator == num2.Denominator;
        }

        public static bool operator !=(RationalNumber num1, RationalNumber num2)
        {
            return !(num1 == num2);
        }

        public static bool operator <(RationalNumber num1, RationalNumber num2)
        {
            return (long)num1.Numerator * num2.Denominator < (long)num2.Numerator * num1.Denominator;
        }

        public static bool operator >(RationalNumber num1, RationalNumber num2)
        {
            return num2 < num1;
        }

        public static bool operator <=(RationalNumber num1, RationalNumber num2)
        {
            return !(num1 > num2);
        }

        public static bool operator >=(RationalNumber num1, RationalNumber num2)
        {
            return !(num1 < num2);
        }

        public override bool Equals(object num)
        {
            if (num is not RationalNumber other) 
                return false;
            return this == other;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Numerator, Denominator);
        }
        #endregion
        #region Арифметические операторы 
        public static RationalNumber operator +(RationalNumber num1, RationalNumber num2)
        {
            int newNum = num1.Numerator * num2.Denominator + num2.Numerator * num1.Denominator;
            int newDen = num1.Denominator * num2.Denominator;
            return new RationalNumber(newNum, newDen);
        }

        public static RationalNumber operator -(RationalNumber num1, RationalNumber num2)
        {
            int newNum = num1.Numerator * num2.Denominator - num2.Numerator * num1.Denominator;
            int newDen = num1.Denominator * num2.Denominator;
            return new RationalNumber(newNum, newDen);
        }

        public static RationalNumber operator *(RationalNumber num1, RationalNumber num2)
        {
            return new RationalNumber(num1.Numerator * num2.Numerator, num1.Denominator * num2.Denominator);
        }

        public static RationalNumber operator /(RationalNumber num1, RationalNumber num2)
        {
            if (num2.Numerator == 0)
                throw new DivideByZeroException("Деление на ноль!");

            return new RationalNumber(num1.Numerator * num2.Denominator, num1.Denominator * num2.Numerator);
        }

        public static RationalNumber operator %(RationalNumber num1, RationalNumber num2)
        {
            int wholePart = (int)(num1 / num2);
            return num1 - wholePart * num2;
        }
        #endregion
        #region Операторы ++, --
        public static RationalNumber operator ++(RationalNumber num)
        {
            return new RationalNumber(num.Numerator + num.Denominator, num.Denominator);
        }

        public static RationalNumber operator --(RationalNumber num)
        {
            return new RationalNumber(num.Numerator - num.Denominator, num.Denominator);
        }
        #endregion
        #region Переопределение ToString() 
        public override string ToString()
        {
            if (Denominator == 1)
                return Numerator.ToString();

            return $"{Numerator}/{Denominator}";
        }
        #endregion
        #region Преобразование типов (int, float)
        public static implicit operator RationalNumber(int value)
        {
            return new RationalNumber(value, 1);
        }

        public static explicit operator float(RationalNumber num)
        {
            return (float)num.Numerator / num.Denominator;
        }

        public static explicit operator int(RationalNumber num)
        {
            return num.Numerator / num.Denominator;
        }

        public static explicit operator RationalNumber(float value)
        {
            const int precision = 1_000_000;
            return new RationalNumber((int)Math.Round(value * precision), precision);
        }
        #endregion
    }
}
