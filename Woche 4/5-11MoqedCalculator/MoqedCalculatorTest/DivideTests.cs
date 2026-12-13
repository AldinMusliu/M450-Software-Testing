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

        [TestMethod]
        [DataRow(10.0, 2.0, 5.0)]
        [DataRow(-10.0, 2.0, -5.0)]
        [DataRow(10.0, -2.0, -5.0)]
        [DataRow(-10.0, -2.0, 5.0)]
        [DataRow(0.0, 5.0, 0.0)]
        public void Divide_ValidNumbers_ReturnsQuotient(double left, double right, double expected)
        {
            double result = _calculator.Divide(left, right);

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void Divide_OneByThree_ReturnsRoundedResult()
        {
            double result = _calculator.Divide(1.0, 3.0);

            Assert.AreEqual(0.333333, result, 0.000001);
        }

        [TestMethod]
        public void Divide_ByZero_ThrowsDivideByZeroException()
        {
            var ex = Assert.ThrowsExactly<DivideByZeroException>(
                () => _calculator.Divide(10.0, 0.0));

            Assert.IsFalse(string.IsNullOrWhiteSpace(ex.Message));
        }

        [TestMethod]
        [DataRow(Max, 1.0, Max)]
        [DataRow(-Max, 1.0, -Max)]
        [DataRow(1.0, Max, 1e-12)]
        [DataRow(1.0, -Max, -1e-12)]
        public void Divide_ValuesAtLimit_ReturnsResult(double left, double right, double expected)
        {
            double result = _calculator.Divide(left, right);

            Assert.AreEqual(expected, result, 1e-20);
        }

        [TestMethod]
        [DataRow(Max + 1, 1.0)]
        [DataRow(-Max - 1, 1.0)]
        [DataRow(1.0, Max + 1)]
        [DataRow(1.0, -Max - 1)]
        public void Divide_OperandOutOfRange_ThrowsArgumentOutOfRangeException(double left, double right)
        {
            var ex = Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => _calculator.Divide(left, right));

            Assert.IsFalse(string.IsNullOrWhiteSpace(ex.Message));
        }

        [TestMethod]
        [DataRow(Max, 0.5)]
        [DataRow(-Max, 0.5)]
        [DataRow(1.0, 1e-13)]
        public void Divide_ResultOutOfRange_ThrowsArgumentOutOfRangeException(double left, double right)
        {
            var ex = Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => _calculator.Divide(left, right));

            Assert.IsFalse(string.IsNullOrWhiteSpace(ex.Message));
        }
    }
}
