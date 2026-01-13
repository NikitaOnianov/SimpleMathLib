using System;
using System.Collections.Generic;

namespace SimpleMathLib
{
    /// <summary>
    /// Класс для вычисления сумм стандартных числовых рядов.
    /// </summary>
    public static class SeriesCalculator
    {
        /// <summary>
        /// Вычисляет сумму первых n членов арифметической прогрессии.
        /// </summary>
        /// <param name="firstTerm">Первый член прогрессии.</param>
        /// <param name="difference">Разность прогрессии.</param>
        /// <param name="n">Количество членов (n ≥ 0).</param>
        /// <returns>Сумма первых n членов арифметической прогрессии.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Если n < 0.</exception>
        public static double SumOfArithmeticProgression(double firstTerm, double difference, int n)
        {
            if (n < 0)
                throw new ArgumentOutOfRangeException(nameof(n), "Количество членов не может быть отрицательным.");

            if (n == 0) return 0.0;

            return n * (2 * firstTerm + (n - 1) * difference) / 2.0;
        }

        /// <summary>
        /// Вычисляет сумму первых n членов геометрической прогрессии.
        /// </summary>
        /// <param name="firstTerm">Первый член прогрессии.</param>
        /// <param name="ratio">Знаменатель прогрессии (отношение последующего к предыдущему).</param>
        /// <param name="n">Количество членов (n ≥ 0).</param>
        /// <returns>Сумма первых n членов геометрической прогрессии.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Если n < 0.</exception>
        public static double SumOfGeometricProgression(double firstTerm, double ratio, int n)
        {
            if (n < 0)
                throw new ArgumentOutOfRangeException(nameof(n), "Количество членов не может быть отрицательным.");

            if (n == 0) return 0.0;

            if (ratio == 1.0) return firstTerm * n;

            return firstTerm * (1.0 - Math.Pow(ratio, n)) / (1.0 - ratio);
        }

        /// <summary>
        /// Вычисляет сумму первых n членов произвольного числового ряда.
        /// </summary>
        /// <param name="termFormula">Функция, вычисляющая i-й член ряда (i ≥ 1).</param>
        /// <param name="n">Количество членов (n ≥ 0).</param>
        /// <returns>Сумма первых n членов ряда.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Если n < 0.</exception>
        public static double SumOfSeries(Func<int, double> termFormula, int n)
        {
            if (n < 0)
                throw new ArgumentOutOfRangeException(nameof(n), "Количество членов не может быть отрицательным.");

            double sum = 0.0;
            for (int i = 1; i <= n; i++)
            {
                sum += termFormula(i);
            }
            return sum;
        }
    }
}
