using Moq;
using MoqedCalculator;

namespace MoqedCalculatorTest
{
    [TestClass]
    public sealed class ConvertWithMoqTests
    {
        [TestMethod]
        public void ConvertChfToUsd_TenChf_ReturnsTwentyUsd()
        {
            Mock<IExchangeRateProvider> exProvider = new();
            exProvider.Setup(m => m.GetRate(Currency.USD, Currency.CHF)).Returns(2);
            var uut = new Calculator(exProvider.Object);

            double result = uut.ConvertChfToUsd(10);

            Assert.AreEqual(20.0, result, 1e-9);
        }
    }
}
