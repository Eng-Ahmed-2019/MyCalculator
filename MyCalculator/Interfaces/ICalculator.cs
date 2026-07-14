namespace MyCalculator.Interfaces
{
    public interface ICalculator
    {
        double Add(params double[] numbers);

        double Subtract(params double[] numbers);

        double Multiply(params double[] numbers);

        double Divide(params double[] numbers);

        double Modulus(double x, double y);

        double Power(double x, double y);

        double SquareRoot(double x);

        double Average(params double[] numbers);

        double Max(params double[] numbers);

        double Min(params double[] numbers);

        double Absolute(double x);

        void PrintMultiplicationTable(double number);
    }
}