namespace Bank;

public class Bankkonto
{
    public decimal Guthaben { get; private set; }
    public decimal Zinssatz { get; }

    private decimal aufgelaufenerZins;
    private DateTime letztesDatum;

    public Bankkonto(DateTime eroeffnung, decimal zinssatz)
    {
        letztesDatum = eroeffnung;
        Zinssatz = zinssatz;
    }

    public void ZahleEin(decimal betrag, DateTime datum)
    {
        if (betrag <= 0)
            throw new ArgumentException("Betrag muss grösser als 0 sein.");

        BerechneZins(datum);
        Guthaben += betrag;
    }

    public void Beziehe(decimal betrag, DateTime datum)
    {
        if (betrag <= 0)
            throw new ArgumentException("Betrag muss grösser als 0 sein.");

        BerechneZins(datum);
        Guthaben -= betrag;
    }

    public void Kontoabschluss(DateTime datum)
    {
        BerechneZins(datum);
        Guthaben += Math.Round(aufgelaufenerZins, 2);
        aufgelaufenerZins = 0;
    }

    private void BerechneZins(DateTime datum)
    {
        int tage = (datum - letztesDatum).Days;
        aufgelaufenerZins += Guthaben * Zinssatz * tage / 365;
        letztesDatum = datum;
    }
}