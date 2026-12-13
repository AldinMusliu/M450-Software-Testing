namespace MoqedCalculator
{
    public enum Currency
    {
        UNKNOWN = 0,
        CHF,
        USD,
    }

    public interface IExchangeRateProvider
    {
        /// <summary>
        /// Liefert, wie viele Einheiten <paramref name="dst"/> man für 1 Einheit <paramref name="per"/> erhält.
        /// Beispiel: GetRate(Currency.USD, Currency.CHF) = 1.25 heisst 1 CHF = 1.25 USD.
        /// </summary>
        double GetRate(Currency dst, Currency per);
    }
}
