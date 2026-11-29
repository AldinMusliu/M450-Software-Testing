using Bank;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Bank.Tests;

[TestClass]
public class BankkontoTests
{
    private readonly DateTime start = new DateTime(2026, 1, 1);

    // Teil 1: kleine Tests, so wie sie mit TDD entstehen

    [TestMethod]
    public void NeuesKonto_HatGuthabenNull()
    {
        var konto = new Bankkonto(start, 0.01m);

        Assert.AreEqual(0m, konto.Guthaben);
    }

    [TestMethod]
    public void ZahleEin_100_GuthabenIst100()
    {
        var konto = new Bankkonto(start, 0.01m);

        konto.ZahleEin(100m, start);

        Assert.AreEqual(100m, konto.Guthaben);
    }

    [TestMethod]
    public void Beziehe_30_GuthabenIst70()
    {
        var konto = new Bankkonto(start, 0.01m);
        konto.ZahleEin(100m, start);

        konto.Beziehe(30m, start);

        Assert.AreEqual(70m, konto.Guthaben);
    }

    [TestMethod]
    public void ZahleEin_Null_GibtFehler()
    {
        var konto = new Bankkonto(start, 0.01m);
        bool fehler = false;

        try { konto.ZahleEin(0m, start); }
        catch (ArgumentException) { fehler = true; }

        Assert.IsTrue(fehler);
    }

    [TestMethod]
    public void Beziehe_Negativ_GibtFehler()
    {
        var konto = new Bankkonto(start, 0.01m);
        bool fehler = false;

        try { konto.Beziehe(-10m, start); }
        catch (ArgumentException) { fehler = true; }

        Assert.IsTrue(fehler);
    }

    [TestMethod]
    public void Kontoabschluss_NachEinemJahr_GibtEinProzentZins()
    {
        var konto = new Bankkonto(start, 0.01m);
        konto.ZahleEin(1000m, start);

        konto.Kontoabschluss(new DateTime(2027, 1, 1));

        Assert.AreEqual(1010m, konto.Guthaben);
    }

    // Teil 2: Validierung nach AAA-Pattern

    [TestMethod]
    public void Validierung_AblaufEinJahr()
    {
        // Arrange
        var konto = new Bankkonto(new DateTime(2026, 3, 1), 0.01m);

        // Act
        konto.ZahleEin(1000m, new DateTime(2026, 3, 1));
        konto.ZahleEin(1000m, new DateTime(2026, 7, 1));
        konto.Beziehe(3000m, new DateTime(2026, 8, 1));
        konto.ZahleEin(2000m, new DateTime(2026, 10, 1));
        konto.Kontoabschluss(new DateTime(2026, 12, 31));

        // Assert
        Assert.AreEqual(1005.86m, konto.Guthaben);
    }
}