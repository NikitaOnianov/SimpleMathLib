using System;
using System.Collections.Generic;

namespace SimpleMathLib
{
    /// <summary>
    /// Вспомогательные методы для работы с арифметическими и геометрическими прогрессиями:
    /// проверка, генерация, частные суммы.
    /// </summary>
    public static class ArithmeticGeometricHelpers
    {
        /// <summary>
        /// Проверяет, является ли последовательность арифметической прогрессией.
        /// </summary>
        /// <param name="sequence">Последовательность чисел.</param>
        /// <returns>true, если последовательность — арифметическая прогрессия; иначе false.</returns>
        public static bool IsArithmeticSequence(IReadOnlyList<double> sequence)
        {
            if (sequence == null || sequence.Count < 2) return true;

            double diff = sequence[1] - sequence[0];
            for (int i = 2; i < sequence.Count; i++)
            {
                if (sequence[i] - sequence[i - 1] != diff) return false;
            }
            return true;
        }

        /// <summary>
        /// Генерирует члены арифметической прогрессии.
        /// </summary>
        /// <param name="firstTerm">Первый член прогрессии.</param>
        /// <param name="difference">Разность прогрессии.</param>
        /// <param name="count">Количество членов (count ≥ 0).</param>
        /// <returns>Перечислимый объект с членами прогрессии.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Если count < 0.</exception>
        public static IEnumerable<double> GenerateArithmeticProgression(
     double firstTerm,
     double difference,
     int count)
        {
            if (count < 0)
                throw new ArgumentOutOfRangeException(nameof(count), "Количество членов не может быть отрицательным.");

            for (int i = 0; i < count; i++)
            {
                yield return firstTerm + i * difference;
            }
        }

        /// <summary>
        /// Генерирует члены геометрической прогрессии.
        /// </summary>
        /// <param name="firstTerm">Первый член прогрессии.</param>
        /// <param name="ratio">Знаменатель прогрессии (отношение последующего к предыдущему).</param>
        /// <param name="count">Количество членов (count ≥ 0).</param>
        /// <returns>Перечислимый объект с членами прогрессии.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Если count < 0.</exception>
        public static IEnumerable<double> GenerateGeometricProgression(
            double firstTerm,
            double ratio,
            int count)
        {
            if (count < 0)
                throw new ArgumentOutOfRangeException(nameof(count), "Количество членов не может быть отрицательным.");


            double current = firstTerm;
            for (int i = 0; i < count; i++)
            {
                yield return current;
                current *= ratio;
            }
        }

        /// <summary>
        /// Вычисляет сумму бесконечной геометрической прогрессии (при |ratio| < 1).
        /// </summary>
        /// <param name="firstTerm">Первый член прогрессии.</param>
        /// <param name="ratio">Знаменатель прогрессии.</param>
        /// <returns>Сумму бесконечного сходящегося ряда.</returns>
        /// <exception cref="ArgumentException">
        /// Если |ratio| ≥ 1 (ряд не сходится).
        /// </exception>
        public static double SumOfInfiniteGeometricProgression(double firstTerm, double ratio)
        {
            if (Math.Abs(ratio) >= 1.0)
                throw new ArgumentException(
                    "Знаменатель должен быть по модулю меньше 1 для сходимости ряда.",
                    nameof(ratio));


            return firstTerm / (1.0 - ratio);
        }

        /// <summary>
        /// Вычисляет сумму квадратов первых n натуральных чисел.
        /// </summary>
        /// <param name="n">Количество чисел (n ≥ 0).</param>
        /// <returns>Сумму 1² + 2² + ... + n².</returns>
        /// <exception cref="ArgumentOutOfRangeException">Если n < 0.</exception>
        public static long SumOfSquares(int n)
        {
            if (n < 0)
                throw new ArgumentOutOfRangeException(nameof(n), "n не может быть отрицательным.");


            return (long)n * (n + 1) * (2 * n + 1) / 6;
        }

        /// <summary>
        /// Вычисляет сумму кубов первых n натуральных чисел.
        /// </summary>
        /// <param name="n">Количество чисел (n ≥ 0).</param>
        /// <returns>Сумму 1³ + 2³ + ... + n³.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Если n < 0.</exception>
        public static long SumOfCubes(int n)
        {
            if (n < 0)
                throw new ArgumentOutOfRangeException(nameof(n), "n не может быть отрицательным.");

            long sum = (long)n * (n + 1) / 2;
            return sum * sum; // (n(n+1)/2)^2
        }
    }
}
