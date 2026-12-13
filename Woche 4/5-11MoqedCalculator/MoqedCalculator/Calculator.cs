namespace MoqedCalculator
{
    public class Calculator : ICalculator
    {
        private const double Max = 1e12;

        private readonly IExchangeRateProvider _exchangeRateProvider;
        private readonly IExpressionEvaluator? _expressionEvaluator;

        public Calculator(IExchangeRateProvider exchangeRateProvider)
            : this(exchangeRateProvider, null)
        {
        }

        public Calculator(IExchangeRateProvider exchangeRateProvider, IExpressionEvaluator? expressionEvaluator)
        {
            ArgumentNullException.ThrowIfNull(exchangeRateProvider);

            _exchangeRateProvider = exchangeRateProvider;
            _expressionEvaluator = expressionEvaluator;
        }

        public double Add(double left, double right)
        {
            throw new NotImplementedException();
        }

        public double Subtract(double left, double right)
        {
            throw new NotImplementedException();
        }

        public double Multiply(double left, double right)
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

        public double ConvertChfToUsd(double chf)
        {
            return ConvertCurrency(chf, Currency.CHF, Currency.USD);
        }

        public double ConvertUsdToChf(double usd)
        {
            return ConvertCurrency(usd, Currency.USD, Currency.CHF);
        }

        public double Eval(string expression)
        {
            ArgumentNullException.ThrowIfNull(expression);

            if (_expressionEvaluator is null)
            {
                throw new InvalidOperationException("Es wurde kein IExpressionEvaluator übergeben.");
            }

            if (!_expressionEvaluator.ExpressionValidate(expression))
            {
                throw new ArgumentException($"Der Ausdruck «{expression}» kann nicht ausgewertet werden.", nameof(expression));
            }

            double result = _expressionEvaluator.ExpressionEvaluate(expression);

            CheckRange(result, nameof(result));
            return result;
        }

        public double CollectDataFrom(IDataService dataService)
        {
            ArgumentNullException.ThrowIfNull(dataService);

            double sum = 0;

            if (!dataService.GetFirst(out int value))
            {
                return sum;
            }

            sum += value;
            CheckRange(sum, nameof(sum));

            while (dataService.GetNext(out value))
            {
                sum += value;
                CheckRange(sum, nameof(sum));
            }

            return sum;
        }

        private double ConvertCurrency(double amount, Currency from, Currency to)
        {
            CheckRange(amount, nameof(amount));

            double rate = _exchangeRateProvider.GetRate(to, from);

            if (rate <= 0)
            {
                throw new InvalidOperationException($"Ungültiger Umrechnungskurs {rate} für {from} -> {to}.");
            }

            double result = amount * rate;

            CheckRange(result, nameof(result));
            return result;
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
