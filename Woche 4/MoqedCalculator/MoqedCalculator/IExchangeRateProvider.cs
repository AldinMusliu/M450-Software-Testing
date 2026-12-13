namespace MoqedCalculator
{
    public enum Currency
    {
        UNKNOWN = 0,
        CHF,
        USD,
    }

    /*
     * Aufgabe 5-10, Teil 2: Plan für die Währungsumrechnung
     *
     * - Der Calculator bekommt eine Instanz von IExchangeRateProvider über den Konstruktor
     *   (Dependency Injection) und speichert sie in einem privaten Feld. Er erzeugt den Dienst
     *   nicht selbst -> lose Kopplung, der Dienst ist austauschbar (echter REST-Dienst, Testdouble).
     * - GetRate(dst, per) liefert, wie viele Einheiten dst man für 1 Einheit per erhält:
     *     ConvertChfToUsd(chf) = chf * GetRate(Currency.USD, Currency.CHF)
     *     ConvertUsdToChf(usd) = usd * GetRate(Currency.CHF, Currency.USD)
     * - Betrag und Ergebnis werden wie bei Divide auf +/- 10^12 geprüft.
     *   Ein Kurs <= 0 ist ungültig -> Exception.
     * - Testen: Im Test bekommt der Calculator statt des echten Dienstes ein Testdouble
     *   (eigener Stub oder Mock mit Moq), das einen festen Kurs liefert. Die Tests sind damit
     *   unabhängig vom echten Dienst und vom aktuellen Kurs und jederzeit reproduzierbar.
     * - Mit einem Mock lässt sich zusätzlich prüfen, dass GetRate genau einmal mit den
     *   richtigen Währungen aufgerufen wird.
     */
    public interface IExchangeRateProvider
    {
        double GetRate(Currency dst, Currency per);
    }
}