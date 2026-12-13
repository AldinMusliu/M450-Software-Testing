using MoqedCalculator;

namespace MoqedCalculatorTest
{
    public class ExchangeRateStub : IExchangeRateProvider
    {
        public double GetRate(Currency dst, Currency per)
        {
            return 2;
        }
    }
}
