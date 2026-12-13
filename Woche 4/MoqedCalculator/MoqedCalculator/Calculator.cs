namespace MoqedCalculator
{
    public class Calculator : ICalculator
    {
        private const double Max = 1e12;

        public Calculator()
        {
        }

        public double Add(double left, double right)
        {
            throw new NotImplementedException();
        }

        public double ConvertChfToUsd(double chf)
        {
            throw new NotImplementedException();
        }

        public double ConvertUsdToChf(double usd)
        {
            throw new NotImplementedException();
        }

        public double Divide(double left, double right)
        {
            CheckRange(left, nameof(left));
            CheckRange(right, nameof(right));

            if (right == 0)
            {
                throw new DivideByZeroException("Division durch 0 ist nicht erlaubt.");
            }

            double result = left / right;

            CheckRange(result, nameof(result));
            return result;
        }

        public double Multiply(double left, double right)
        {
            throw new NotImplementedException();
        }

        public double Subtract(double left, double right)
        {
            throw new NotImplementedException();
        }

        private static void CheckRange(double value, string paramName)
        {
            if (Math.Abs(value) > Max)
            {
                throw new ArgumentOutOfRangeException(paramName, value,
                    $"Der Wert muss zwischen -{Max} und {Max} liegen.");
            }
        }
    }
}