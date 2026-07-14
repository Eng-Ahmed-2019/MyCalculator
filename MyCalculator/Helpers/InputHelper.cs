namespace MyCalculator.Helpers
{
    public static class InputHelper
    {
        public static double ReadNumber(string message)
        {
            double number;

            while (true)
            {
                Console.Write(message);

                if (double.TryParse(Console.ReadLine(), out number))
                    return number;

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid number.");
                Console.ResetColor();
            }
        }

        public static int ReadInteger(string message)
        {
            int number;

            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out number))
                    return number;

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid number.");
                Console.ResetColor();
            }
        }
    }
}