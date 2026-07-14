namespace MyCalculator.Models
{
    public class Operation
    {
        public DateTime Date { get; set; }

        public string Expression { get; set; } = string.Empty;

        public double Result { get; set; }

        public override string ToString()
        {
            return $"{Date:yyyy-MM-dd HH:mm:ss} | {Expression} = {Result}";
        }
    }
}