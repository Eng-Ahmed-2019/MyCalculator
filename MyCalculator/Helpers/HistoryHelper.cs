using MyCalculator.Models;

namespace MyCalculator.Helpers
{
    public static class HistoryHelper
    {
        private static readonly List<Operation> operations = new();

        public static void Add(Operation operation)
        {
            operations.Add(operation);

            File.AppendAllText("History.txt",
                operation + Environment.NewLine);
        }

        public static void Show()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine("\n========== HISTORY ==========\n");

            Console.ResetColor();

            if (operations.Count == 0)
            {
                Console.WriteLine("No operations yet.\n");
                return;
            }

            foreach (var operation in operations)
            {
                Console.WriteLine(operation);
            }

            Console.WriteLine();
        }

        public static void Clear()
        {
            operations.Clear();

            File.WriteAllText("History.txt", "");

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("\nHistory cleared successfully.\n");

            Console.ResetColor();
        }
    }
}