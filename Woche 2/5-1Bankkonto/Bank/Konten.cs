namespace Bank;

public interface IKonto
{
    decimal Guthaben { get; }
    void ZahleEin(decimal betrag);
    void Beziehe(decimal betrag);
}

// Basisklasse aus 2-4: Einzahlen und Beziehen gelten für alle Konten
public abstract class Konto : IKonto
{
    public decimal Guthaben { get; protected set; }

    protected Konto(decimal startGuthaben)
    {
        Guthaben = startGuthaben;
    }

    // S2: Betrag wird direkt gutgeschrieben
    public void ZahleEin(decimal betrag)
    {
        if (betrag <= 0)
            throw new ArgumentException("Betrag muss grösser als 0 sein.");

        Guthaben += betrag;
    }

    // S4: Betrag wird direkt abgebucht
    public void Beziehe(decimal betrag)
    {
        if (betrag <= 0)
            throw new ArgumentException("Betrag muss grösser als 0 sein.");

        PruefeBezug(betrag);
        Guthaben -= betrag;
    }

    // Jede Kontoart prüft hier ihre eigene Regel
    protected abstract void PruefeBezug(decimal betrag);
}

// R2: Privatkonto darf bis 1000 CHF überzogen werden
public class Privatkonto : Konto
{
    public const decimal Ueberziehungslimite = 1000;

    public Privatkonto(decimal startGuthaben) : base(startGuthaben) { }

    protected override void PruefeBezug(decimal betrag)
    {
        if (Guthaben - betrag < -Ueberziehungslimite)
            throw new InvalidOperationException("Überziehungslimite erreicht.");
    }
}

// R3: Sparkonto darf nicht überzogen werden
public class Sparkonto : Konto
{
    public Sparkonto(decimal startGuthaben) : base(startGuthaben) { }

    protected override void PruefeBezug(decimal betrag)
    {
        if (betrag > Guthaben)
            throw new InvalidOperationException("Saldo zu klein.");
    }
}

// R7: Jugendkonto darf nicht überzogen werden
// R13: Jugendkonto hat eine Bezugslimite von 200 CHF pro Bezug
public class Jugendkonto : Konto
{
    public const decimal Bezugslimite = 200;

    public Jugendkonto(decimal startGuthaben) : base(startGuthaben) { }

    protected override void PruefeBezug(decimal betrag)
    {
        if (betrag > Bezugslimite)
            throw new InvalidOperationException("Bezugslimite überschritten.");

        if (betrag > Guthaben)
            throw new InvalidOperationException("Saldo zu klein.");
    }
}