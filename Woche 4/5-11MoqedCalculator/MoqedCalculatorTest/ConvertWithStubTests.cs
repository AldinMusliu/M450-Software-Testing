using MoqedCalculator;

namespace MoqedCalculatorTest
{
    [TestClass]
    public sealed class ConvertWithStubTests
    {
        [TestMethod]
        public void ConvertChfToUsd_TenChf_ReturnsTwentyUsd()
        {
            var exProvider = new ExchangeRateStub();
            var uut = new Calculator(exProvider);

            double result = uut.ConvertChfToUsd(10);

            Assert.AreEqual(20.0, result, 1e-9);
        }
    }
}
