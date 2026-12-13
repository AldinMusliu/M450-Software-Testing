using Moq;
using MoqedCalculator;

namespace MoqedCalculatorTest
{
    [TestClass]
    public sealed class ConvertCurrencyTests
    {
        private const double Max = 1e12;
        private const double UsdPerChf = 1.25;
        private const double ChfPerUsd = 0.80;

        private Mock<IExchangeRateProvider> _exProvider = null!;
        private Calculator _uut = null!;

        [TestInitialize]
        public void Setup()
        {
            _exProvider = new Mock<IExchangeRateProvider>();
            _exProvider.Setup(m => m.GetRate(Currency.USD, Currency.CHF)).Returns(UsdPerChf);
            _exProvider.Setup(m => m.GetRate(Currency.CHF, Currency.USD)).Returns(ChfPerUsd);

            _uut = new Calculator(_exProvider.Object);
        }

        [TestCleanup]
        public void Cleanup()
        {
            _exProvider.VerifyNoOtherCalls();
        }

        [TestMethod]
        [DataRow(10.0, 12.5)]
        [DataRow(100.0, 125.0)]
        [DataRow(0.0, 0.0)]
        [DataRow(-10.0, -12.5)]
        public void ConvertChfToUsd_ValidAmount_ReturnsUsd(double chf, double expectedUsd)
        {
            double result = _uut.ConvertChfToUsd(chf);

            Assert.AreEqual(expectedUsd, result, 1e-9);
            _exProvider.Verify(m => m.GetRate(Currency.USD, Currency.CHF), Times.Once());
        }

        [TestMethod]
        [DataRow(10.0, 8.0)]
        [DataRow(100.0, 80.0)]
        [DataRow(0.0, 0.0)]
        [DataRow(-10.0, -8.0)]
        public void ConvertUsdToChf_ValidAmount_ReturnsChf(double usd, double expectedChf)
        {
            double result = _uut.ConvertUsdToChf(usd);

            Assert.AreEqual(expectedChf, result, 1e-9);
            _exProvider.Verify(m => m.GetRate(Currency.CHF, Currency.USD), Times.Once());
        }

        [TestMethod]
        public void ConvertChfToUsd_AndBack_ReturnsOriginalAmount()
        {
            double usd = _uut.ConvertChfToUsd(10);
            double chf = _uut.ConvertUsdToChf(usd);

            Assert.AreEqual(10.0, chf, 1e-9);
            _exProvider.Verify(m => m.GetRate(Currency.USD, Currency.CHF), Times.Once());
            _exProvider.Verify(m => m.GetRate(Currency.CHF, Currency.USD), Times.Once());
        }

        [TestMethod]
        [DataRow(Max + 1)]
        [DataRow(-Max - 1)]
        public void ConvertChfToUsd_AmountOutOfRange_ThrowsWithoutCallingProvider(double chf)
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _uut.ConvertChfToUsd(chf));

            _exProvider.Verify(m => m.GetRate(It.IsAny<Currency>(), It.IsAny<Currency>()), Times.Never());
        }

        [TestMethod]
        public void ConvertChfToUsd_ResultOutOfRange_ThrowsArgumentOutOfRangeException()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _uut.ConvertChfToUsd(Max));

            _exProvider.Verify(m => m.GetRate(Currency.USD, Currency.CHF), Times.Once());
        }

        [TestMethod]
        [DataRow(0.0)]
        [DataRow(-1.25)]
        public void ConvertChfToUsd_InvalidRate_ThrowsInvalidOperationException(double rate)
        {
            _exProvider.Setup(m => m.GetRate(Currency.USD, Currency.CHF)).Returns(rate);

            Assert.ThrowsExactly<InvalidOperationException>(() => _uut.ConvertChfToUsd(10));

            _exProvider.Verify(m => m.GetRate(Currency.USD, Currency.CHF), Times.Once());
        }
    }
}
