using MyCalculator.Interfaces;

namespace MyCalculator.Services
{
    public class CalculatorService : ICalculator
    {
        public double Add(params double[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
                throw new ArgumentException("At least one number is required.");

            return numbers.Sum();
        }

        public double Subtract(params double[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
                throw new ArgumentException("At least one number is required.");

            double result = numbers[0];

            for (int i = 1; i < numbers.Length; i++)
            {
                result -= numbers[i];
            }

            return result;
        }

        public double Multiply(params double[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
                throw new ArgumentException("At least one number is required.");

            double result = 1;

            foreach (double number in numbers)
            {
                result *= number;
            }

            return result;
        }

        public double Divide(params double[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
                throw new ArgumentException("At least one number is required.");

            double result = numbers[0];

            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] == 0)
                    throw new DivideByZeroException("Cannot divide by zero.");

                result /= numbers[i];
            }

            return result;
        }

        public double Modulus(double x, double y)
        {
            if (y == 0)
                throw new DivideByZeroException("Cannot divide by zero.");

            return x % y;
        }

        public double Power(double x, double y)
        {
            return Math.Pow(x, y);
        }

        public double SquareRoot(double x)
        {
            if (x < 0)
                throw new ArgumentException("Negative numbers have no real square root.");

            return Math.Sqrt(x);
        }

        public double Average(params double[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
                throw new ArgumentException("At least one number is required.");

            return numbers.Average();
        }

        public double Max(params double[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
                throw new ArgumentException("At least one number is required.");

            return numbers.Max();
        }

        public double Min(params double[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
                throw new ArgumentException("At least one number is required.");

            return numbers.Min();
        }

        public double Absolute(double x)
        {
            return Math.Abs(x);
        }

        public void PrintMultiplicationTable(double number)
        {
            Console.WriteLine();

            for (int i = 1; i <= 12; i++)
            {
                Console.WriteLine($"{number} x {i} = {(number * i):0.##}");
            }

            Console.WriteLine();
        }
    }
}