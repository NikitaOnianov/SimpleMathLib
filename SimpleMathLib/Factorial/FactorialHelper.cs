using System;
using System.Numerics;

namespace SimpleMathLib
{
    /// <summary>
    /// Вспомогательный класс для вычисления факториала числа.
    /// </summary>
    public static class FactorialHelper
    {
        /// <summary>
        /// Вычисляет факториал числа n (n!).
        /// </summary>
        /// <param name="n">Неотрицательное целое число (0 ≤ n ≤ 20).</param>
        /// <returns>Факториал числа n как int.</returns>
        /// <exception cref="ArgumentException">Если n < 0.</exception>
        /// <exception cref="OverflowException">Если n > 20 (риск переполнения int).</exception>
        public static int Factorial(int n)
        {
            if (n < 0)
                throw new ArgumentException("Факториал не определён для отрицательных чисел.", nameof(n));

            if (n > 20)
                throw new OverflowException("Значение n слишком велико: переполнение типа int при n > 20.");

            int result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }

        /// <summary>
        /// Вычисляет факториал числа n (n!) с использованием BigInteger для больших значений.
        /// </summary>
        /// <param name="n">Неотрицательное целое число.</param>
        /// <returns>Факториал числа n как BigInteger.</returns>
        /// <exception cref="ArgumentException">Если n < 0.</exception>
        public static BigInteger FactorialBig(int n)
        {
            if (n < 0)
                throw new ArgumentException("Факториал не определён для отрицательных чисел.", nameof(n));

            BigInteger result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }
    }
}
