using Moq;
using MoqedCalculator;

namespace MoqedCalculatorTest
{
    [TestClass]
    public sealed class DivideTests
    {
        private const double Max = 1e12;
        private Calculator _calculator = null!;

        [TestInitialize]
        public void Setup()
        {
            _calculator = new Calculator(Mock.Of<IExchangeRateProvider>());
        }

        // left, right, expected, delta
        [TestMethod]
        [DataRow(10.0, 2.0, 5.0, 0.0)]
        [DataRow(-10.0, 2.0, -5.0, 0.0)]
        [DataRow(10.0, -2.0, -5.0, 0.0)]
        [DataRow(-10.0, -2.0, 5.0, 0.0)]
        [DataRow(0.0, 5.0, 0.0, 0.0)]
        [DataRow(1.0, 3.0, 0.333333, 0.000001)]
        [DataRow(Max, 1.0, Max, 0.0)]
        [DataRow(-Max, 1.0, -Max, 0.0)]
        [DataRow(1.0, Max, 1e-12, 1e-20)]
        [DataRow(1.0, -Max, -1e-12, 1e-20)]
        public void Divide_ValidNumbers_ReturnsQuotient(double left, double right, double expected, double delta)
        {
            double result = _calculator.Divide(left, right);

            Assert.AreEqual(expected, result, delta);
        }

        [TestMethod]
        public void Divide_ByZero_ThrowsDivideByZeroException()
        {
            var ex = Assert.ThrowsExactly<DivideByZeroException>(
                () => _calculator.Divide(10.0, 0.0));

            Assert.IsFalse(string.IsNullOrWhiteSpace(ex.Message));
        }

        [TestMethod]
        [DataRow(Max + 1, 1.0)]   // Operand zu gross
        [DataRow(-Max - 1, 1.0)]
        [DataRow(1.0, Max + 1)]
        [DataRow(1.0, -Max - 1)]
        [DataRow(Max, 0.5)]       // Ergebnis zu gross
        [DataRow(-Max, 0.5)]
        [DataRow(1.0, 1e-13)]
        public void Divide_OutOfRange_ThrowsArgumentOutOfRangeException(double left, double right)
        {
            var ex = Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => _calculator.Divide(left, right));

            Assert.IsFalse(string.IsNullOrWhiteSpace(ex.Message));
        }
    }
}
