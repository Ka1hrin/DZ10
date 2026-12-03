using System;

namespace Laba12
{
    public class ComplexNumber
    {
        public double Real { get; }
        public double Imaginary { get; }

        public ComplexNumber(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        #region Перегрузка арифметических операторов +, -, *
        public static ComplexNumber operator +(ComplexNumber num1, ComplexNumber num2)
        {
            return new ComplexNumber(num1.Real + num2.Real, num1.Imaginary + num2.Imaginary);
        }

        public static ComplexNumber operator -(ComplexNumber num1, ComplexNumber num2)
        {
            return new ComplexNumber(num1.Real - num2.Real, num1.Imaginary - num2.Imaginary);
        }

        public static ComplexNumber operator *(ComplexNumber num1, ComplexNumber num2)
        {
            double newReal = num1.Real * num2.Real - num1.Imaginary * num2.Imaginary;
            double newImaginary = num1.Real * num2.Imaginary + num1.Imaginary * num2.Real;
            return new ComplexNumber(newReal, newImaginary);
        }
        #endregion
        #region Проверка на равенство 
        public static bool operator ==(ComplexNumber num1, ComplexNumber num2)
        {
            if (ReferenceEquals(num1, null) && ReferenceEquals(num2, null)) 
                return true;
            if (ReferenceEquals(num1, null) || ReferenceEquals(num2, null)) 
                return false;

            return num1.Real == num2.Real && num1.Imaginary == num2.Imaginary;
        }

        public static bool operator !=(ComplexNumber num1, ComplexNumber num2)
        {
            return !(num1 == num2);
        }

        public override bool Equals(object num)
        {
            if (num is not ComplexNumber other) 
                return false;
            return this == other;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Real, Imaginary);
        }
        #endregion
        #region Переопределение ToString()
        public override string ToString()
        {
            string sign = Imaginary < 0 ? "-" : "+";

            double absImaginary = Math.Abs(Imaginary);

            if (Imaginary == 0)
                return $"{Real}";

            if (Real == 0)
                return $"{Imaginary}i";

            return $"{Real} {sign} {absImaginary}i";
        }
        #endregion
    }
}