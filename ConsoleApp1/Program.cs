using System;
using SimpleMathLib;

namespace MathLibTestApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ТЕСТИРОВАНИЕ БИБЛИОТЕКИ SimpleMathLib\n");

            TestFactorial();
            TestSeriesCalculator();
            TestArithmeticGeometricHelpers();

            Console.WriteLine("\nВсе тесты завершены.");
        }

        static void TestFactorial()
        {
            Console.WriteLine("=== Тестирование FactorialHelper ===");

            // Корректные значения
            Console.WriteLine($"Factorial(0) = {FactorialHelper.Factorial(0)}"); // 1
            Console.WriteLine($"Factorial(5) = {FactorialHelper.Factorial(5)}"); // 120

            // Переполнение int
            try
            {
                Console.WriteLine($"Factorial(21) = {FactorialHelper.Factorial(21)}");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"Ошибка (переполнение): {ex.Message}");
            }

            // Отрицательный аргумент
            try
            {
                Console.WriteLine($"Factorial(-1) = {FactorialHelper.Factorial(-1)}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка (отрицательный n): {ex.Message} (n = -1)");
            }

            // BigInteger (большие числа)
            Console.WriteLine($"FactorialBig(0) = {FactorialHelper.FactorialBig(0)}"); // 1
            Console.WriteLine($"FactorialBig(1) = {FactorialHelper.FactorialBig(1)}"); // 1
            Console.WriteLine($"FactorialBig(20) = {FactorialHelper.FactorialBig(20)}");
            Console.WriteLine($"FactorialBig(100) = {FactorialHelper.FactorialBig(100)} (длина: {FactorialHelper.FactorialBig(100).ToString().Length} цифр)");
        }

        static void TestSeriesCalculator()
        {
            Console.WriteLine("\n=== Тестирование SeriesCalculator ===");

            // Арифметическая прогрессия: 1, 3, 5, 7, 9 (n=5, a₁=1, d=2)
            double arithSum = SeriesCalculator.SumOfArithmeticProgression(1, 2, 5);
            Console.WriteLine($"Сумма арифметической прогрессии (1+3+5+7+9) = {arithSum}"); // 25

            // Геометрическая прогрессия: 2, 6, 18 (n=3, a₁=2, r=3)
            double geoSum = SeriesCalculator.SumOfGeometricProgression(2, 3, 3);
            Console.WriteLine($"Сумма геометрической прогрессии (2+6+18) = {geoSum}"); // 26

            // Особый случай: r = 1
            double geoSumConst = SeriesCalculator.SumOfGeometricProgression(5, 1, 4);
            Console.WriteLine($"Сумма геометрической прогрессии при r=1 (5+5+5+5) = {geoSumConst}"); // 20

            // Произвольный ряд: сумма квадратов от 1 до 4 (1² + 2² + 3² + 4²)
            double customSum = SeriesCalculator.SumOfSeries(i => i * i, 4);
            Console.WriteLine($"Сумма квадратов (1^2+2^2+3^2+4^2) = {customSum}"); // 30

            // Отрицательные n
            try
            {
                SeriesCalculator.SumOfArithmeticProgression(1, 1, -1);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка (отрицательное n): {ex.Message} (n = -1)");
            }
        }

        static void TestArithmeticGeometricHelpers()
        {
            Console.WriteLine("\n=== Тестирование ArithmeticGeometricHelpers ===");

            // Проверка арифметической прогрессии
            var arithSeq = new double[] { 2, 5, 8, 11 };
            bool isArith = ArithmeticGeometricHelpers.IsArithmeticSequence(arithSeq);
            Console.WriteLine($"Последовательность {string.Join(", ", arithSeq)} — арифметическая? {isArith}"); // true


            var nonArithSeq = new double[] { 1, 2, 4, 8 };
            bool isNotArith = ArithmeticGeometricHelpers.IsArithmeticSequence(nonArithSeq);
            Console.WriteLine($"Последовательность {string.Join(", ", nonArithSeq)} — арифметическая? {isNotArith}"); // false

            // Генерация прогрессий
            var generatedArith = string.Join(", ", ArithmeticGeometricHelpers.GenerateArithmeticProgression(1, 2, 5));
            Console.WriteLine($"Сгенерированная арифметическая прогрессия (a₁=1, шаг=2, n=5): {generatedArith}");


            var generatedGeo = string.Join(", ", ArithmeticGeometricHelpers.GenerateGeometricProgression(2, 3, 4));
            Console.WriteLine($"Сгенерированная геометрическая прогрессия (a₁=2, r=3, n=4): {generatedGeo}");


            // Сумма бесконечной геометрической прогрессии: a₁=1, r=0.5
            double infiniteSum = ArithmeticGeometricHelpers.SumOfInfiniteGeometricProgression(1, 0.5);
            Console.WriteLine($"Сумма бесконечной прогрессии (a₁=1, |r|<1, r=0.5): {infiniteSum}"); // 2


            // Ошибка: |r| >= 1 (ряд не сходится)
            try
            {
                ArithmeticGeometricHelpers.SumOfInfiniteGeometricProgression(1, 2);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка (|r| >= 1): {ex.Message} (r = 2)");
            }

            // Суммы квадратов и кубов
            long sumSquares = ArithmeticGeometricHelpers.SumOfSquares(4);
            Console.WriteLine($"Сумма квадратов от 1^2 до 4^2: {sumSquares}"); // 30


            long sumCubes = ArithmeticGeometricHelpers.SumOfCubes(3);
            Console.WriteLine($"Сумма кубов от 1^3 до 3^3: {sumCubes}"); // 36


            // Граничные случаи для сумм
            long sumSquaresZero = ArithmeticGeometricHelpers.SumOfSquares(0);
            Console.WriteLine($"Сумма квадратов при n=0: {sumSquaresZero}"); // 0


            long sumCubesZero = ArithmeticGeometricHelpers.SumOfCubes(0);
            Console.WriteLine($"Сумма кубов при n=0: {sumCubesZero}"); // 0
        }
    }
}
