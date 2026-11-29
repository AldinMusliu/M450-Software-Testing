using Bank;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Bank.Tests;

[TestClass]
public class KontoTests
{
    // Hilfsmethode: gibt true zurück, wenn die Aktion einen Fehler wirft
    private static bool GibtFehler(Action aktion)
    {
        try { aktion(); return false; }
        catch (Exception) { return true; }
    }

    // ---------- Testfälle aus OneNote ----------

    [TestMethod]
    public void R2_Privatkonto_KannBisLimiteUeberzogenWerden()
    {
        var konto = new Privatkonto(0);

        konto.Beziehe(600);
        konto.Beziehe(400);

        Assert.IsTrue(GibtFehler(() => konto.Beziehe(1)));
        Assert.AreEqual(-1000m, konto.Guthaben);
    }

    [TestMethod]
    public void R3_Sparkonto_KannNichtUeberzogenWerden()
    {
        var konto = new Sparkonto(500);

        konto.Beziehe(500);

        Assert.IsTrue(GibtFehler(() => konto.Beziehe(1)));
        Assert.AreEqual(0m, konto.Guthaben);
    }

    [TestMethod]
    public void R7_Jugendkonto_KannNichtUeberzogenWerden()
    {
        var konto = new Jugendkonto(150);

        konto.Beziehe(100);
        konto.Beziehe(50);

        Assert.IsTrue(GibtFehler(() => konto.Beziehe(1)));
        Assert.AreEqual(0m, konto.Guthaben);
    }

    [TestMethod]
    public void R13_Jugendkonto_HatBezugslimiteProBezug()
    {
        var konto = new Jugendkonto(1000);

        konto.Beziehe(200);

        Assert.IsTrue(GibtFehler(() => konto.Beziehe(201)));
        Assert.AreEqual(800m, konto.Guthaben);
    }

    [TestMethod]
    public void S2_Einzahlen_WirdGutgeschrieben()
    {
        var konto = new Privatkonto(100);

        konto.ZahleEin(50);

        Assert.IsTrue(GibtFehler(() => konto.ZahleEin(0)));
        Assert.IsTrue(GibtFehler(() => konto.ZahleEin(-50)));
        Assert.AreEqual(150m, konto.Guthaben);
    }

    [TestMethod]
    public void S4_Abheben_WirdAbgebucht()
    {
        var konto = new Privatkonto(500);

        konto.Beziehe(200);

        Assert.IsTrue(GibtFehler(() => konto.Beziehe(0)));
        Assert.IsTrue(GibtFehler(() => konto.Beziehe(-100)));
        Assert.AreEqual(300m, konto.Guthaben);
    }

    // ---------- Grenzwerte (knapp über der Grenze) ----------

    [TestMethod]
    public void Grenzwert_Privatkonto_1000_01_GibtFehler()
    {
        var konto = new Privatkonto(0);

        Assert.IsTrue(GibtFehler(() => konto.Beziehe(1000.01m)));
        Assert.AreEqual(0m, konto.Guthaben);
    }

    [TestMethod]
    public void Grenzwert_Sparkonto_500_01_GibtFehler()
    {
        var konto = new Sparkonto(500);

        Assert.IsTrue(GibtFehler(() => konto.Beziehe(500.01m)));
        Assert.AreEqual(500m, konto.Guthaben);
    }

    [TestMethod]
    public void Grenzwert_Jugendkonto_150_01_GibtFehler()
    {
        var konto = new Jugendkonto(150);

        Assert.IsTrue(GibtFehler(() => konto.Beziehe(150.01m)));
        Assert.AreEqual(150m, konto.Guthaben);
    }

    [TestMethod]
    public void Grenzwert_Jugendkonto_200_01_GibtFehler()
    {
        var konto = new Jugendkonto(1000);

        Assert.IsTrue(GibtFehler(() => konto.Beziehe(200.01m)));
        Assert.AreEqual(1000m, konto.Guthaben);
    }
}