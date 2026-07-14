using MyCalculator.Enums;
using MyCalculator.Models;
using MyCalculator.Helpers;
using MyCalculator.Services;

namespace LearningCalculator
{
    public class Program
    {
        static void Main(string[] args)
        {
            CalculatorService calculator = new CalculatorService();

            Console.Title = "Advanced Calculator System";

            while (true)
            {
                Console.Clear();

                MenuHelper.ShowMenu();

                int choice = InputHelper.ReadInteger("Choose an option: ");

                try
                {
                    switch ((MenuOption)choice)
                    {
                        case MenuOption.Add:
                            PerformAdd(calculator);
                            break;

                        case MenuOption.Subtract:
                            PerformSubtract(calculator);
                            break;

                        case MenuOption.Multiply:
                            PerformMultiply(calculator);
                            break;

                        case MenuOption.Divide:
                            PerformDivide(calculator);
                            break;

                        case MenuOption.Modulus:
                            PerformModulus(calculator);
                            break;

                        case MenuOption.Power:
                            PerformPower(calculator);
                            break;

                        case MenuOption.SquareRoot:
                            PerformSquareRoot(calculator);
                            break;

                        case MenuOption.Average:
                            PerformAverage(calculator);
                            break;

                        case MenuOption.Maximum:
                            PerformMaximum(calculator);
                            break;

                        case MenuOption.Minimum:
                            PerformMinimum(calculator);
                            break;

                        case MenuOption.Absolute:
                            PerformAbsolute(calculator);
                            break;

                        case MenuOption.MultiplicationTable:
                            PerformTable(calculator);
                            break;

                        case MenuOption.ShowHistory:
                            HistoryHelper.Show();
                            break;

                        case MenuOption.ClearHistory:
                            HistoryHelper.Clear();
                            break;

                        case MenuOption.Exit:
                            Console.WriteLine("\nThank you for using our calculator.");
                            return;

                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nInvalid choice.");
                            Console.ResetColor();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\nError : {ex.Message}");
                    Console.ResetColor();
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }

        static double[] ReadNumbers()
        {
            int count = InputHelper.ReadInteger("How many numbers? ");

            double[] numbers = new double[count];

            for (int i = 0; i < count; i++)
            {
                numbers[i] = InputHelper.ReadNumber($"Number {i + 1}: ");
            }

            return numbers;
        }

        static void SaveHistory(string expression, double result)
        {
            HistoryHelper.Add(new Operation
            {
                Date = DateTime.Now,
                Expression = expression,
                Result = result
            });
        }

        static void PerformAdd(CalculatorService calculator)
        {
            double[] numbers = ReadNumbers();

            double result = calculator.Add(numbers);

            Console.WriteLine($"\nResult = {result}");

            SaveHistory(string.Join(" + ", numbers), result);
        }

        static void PerformSubtract(CalculatorService calculator)
        {
            double[] numbers = ReadNumbers();

            double result = calculator.Subtract(numbers);

            Console.WriteLine($"\nResult = {result}");

            SaveHistory(string.Join(" - ", numbers), result);
        }

        static void PerformMultiply(CalculatorService calculator)
        {
            double[] numbers = ReadNumbers();

            double result = calculator.Multiply(numbers);

            Console.WriteLine($"\nResult = {result}");

            SaveHistory(string.Join(" * ", numbers), result);
        }

        static void PerformDivide(CalculatorService calculator)
        {
            double[] numbers = ReadNumbers();

            double result = calculator.Divide(numbers);

            Console.WriteLine($"\nResult = {result}");

            SaveHistory(string.Join(" / ", numbers), result);
        }

        static void PerformAverage(CalculatorService calculator)
        {
            double[] numbers = ReadNumbers();

            double result = calculator.Average(numbers);

            Console.WriteLine($"\nAverage = {result}");

            SaveHistory($"Average({string.Join(",", numbers)})", result);
        }

        static void PerformMaximum(CalculatorService calculator)
        {
            double[] numbers = ReadNumbers();

            double result = calculator.Max(numbers);

            Console.WriteLine($"\nMaximum = {result}");

            SaveHistory($"Max({string.Join(",", numbers)})", result);
        }

        static void PerformMinimum(CalculatorService calculator)
        {
            double[] numbers = ReadNumbers();

            double result = calculator.Min(numbers);

            Console.WriteLine($"\nMinimum = {result}");

            SaveHistory($"Min({string.Join(",", numbers)})", result);
        }

        static void PerformPower(CalculatorService calculator)
        {
            double x = InputHelper.ReadNumber("Base : ");
            double y = InputHelper.ReadNumber("Exponent : ");

            double result = calculator.Power(x, y);

            Console.WriteLine($"\nResult = {result}");

            SaveHistory($"{x}^{y}", result);
        }

        static void PerformSquareRoot(CalculatorService calculator)
        {
            double x = InputHelper.ReadNumber("Enter number : ");

            double result = calculator.SquareRoot(x);

            Console.WriteLine($"\nResult = {result}");

            SaveHistory($"√{x}", result);
        }

        static void PerformAbsolute(CalculatorService calculator)
        {
            double x = InputHelper.ReadNumber("Enter number : ");

            double result = calculator.Absolute(x);

            Console.WriteLine($"\nResult = {result}");

            SaveHistory($"Abs({x})", result);
        }

        static void PerformModulus(CalculatorService calculator)
        {
            double x = InputHelper.ReadNumber("First Number : ");
            double y = InputHelper.ReadNumber("Second Number : ");

            double result = calculator.Modulus(x, y);

            Console.WriteLine($"\nResult = {result}");

            SaveHistory($"{x}%{y}", result);
        }

        static void PerformTable(CalculatorService calculator)
        {
            double number = InputHelper.ReadNumber("Enter number : ");

            calculator.PrintMultiplicationTable(number);
        }
    }
}