namespace MyCalculator.Helpers
{
    public static class MenuHelper
    {
        public static void ShowMenu()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("-------------------------------------");
            Console.WriteLine("          CALCULATOR SYSTEM");
            Console.WriteLine("-------------------------------------");

            Console.ResetColor();

            Console.WriteLine("1  - Add");

            Console.WriteLine("2  - Subtract");

            Console.WriteLine("3  - Multiply");

            Console.WriteLine("4  - Divide");

            Console.WriteLine("5  - Modulus");

            Console.WriteLine("6  - Power");

            Console.WriteLine("7  - Square Root");

            Console.WriteLine("8  - Average");

            Console.WriteLine("9  - Maximum");

            Console.WriteLine("10 - Minimum");

            Console.WriteLine("11 - Absolute");

            Console.WriteLine("12 - Multiplication Table");

            Console.WriteLine("13 - Show History");

            Console.WriteLine("14 - Clear History");

            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("0  - Exit");

            Console.ResetColor();

            Console.WriteLine();
        }
    }
}