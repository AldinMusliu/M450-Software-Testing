using System.Text.RegularExpressions;
using Moq;
using MoqedCalculator;

namespace MoqedCalculatorTest
{
    [TestClass]
    public sealed class EvalTests
    {
        private const string ValidExpressionPattern = @"^\s*\d+(\.\d+)?\s*(\+|\-|\*|\/)\s*\d+(\.\d+)?$";

        private Mock<IExpressionEvaluator> _evaluator = null!;
        private Calculator _uut = null!;

        [TestInitialize]
        public void Setup()
        {
            _evaluator = new Mock<IExpressionEvaluator>();
            _evaluator.Setup(m => m.ExpressionValidate(It.IsAny<string>())).Returns(false);
            _evaluator.Setup(m => m.ExpressionValidate(It.IsRegex(ValidExpressionPattern))).Returns(true);

            _uut = new Calculator(Mock.Of<IExchangeRateProvider>(), _evaluator.Object);
        }

        [TestCleanup]
        public void Cleanup()
        {
            _evaluator.VerifyNoOtherCalls();
        }

        [TestMethod]
        [DataRow("2 + 3", 5.0)]
        [DataRow("10/4", 2.5)]
        [DataRow("  1.5 * 2", 3.0)]
        [DataRow("7 - 10", -3.0)]
        public void Eval_ValidExpression_ReturnsResult(string expression, double expected)
        {
            _evaluator.Setup(m => m.ExpressionEvaluate(expression)).Returns(expected);

            double result = _uut.Eval(expression);

            Assert.AreEqual(expected, result, 1e-9);
            _evaluator.Verify(m => m.ExpressionValidate(expression), Times.Once());
            _evaluator.Verify(m => m.ExpressionEvaluate(expression), Times.Once());
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("abc")]
        [DataRow("2 +")]
        [DataRow("2 + 3 + 4")]
        [DataRow("-2 + 3")]
        [DataRow("2 ^ 3")]
        public void Eval_InvalidExpression_ThrowsArgumentException(string expression)
        {
            var ex = Assert.ThrowsExactly<ArgumentException>(() => _uut.Eval(expression));

            Assert.AreEqual("expression", ex.ParamName);
            _evaluator.Verify(m => m.ExpressionValidate(expression), Times.Once());
            _evaluator.Verify(m => m.ExpressionEvaluate(It.IsAny<string>()), Times.Never());
        }

        [TestMethod]
        [DataRow("4 * 2", true)]
        [DataRow("4 *", false)]
        public void Eval_ValidationWithLambda_BehavesLikeIsRegex(string expression, bool isValid)
        {
            _evaluator.Setup(m => m.ExpressionValidate(It.IsAny<string>()))
                .Returns((string e) => Regex.IsMatch(e, ValidExpressionPattern));
            _evaluator.Setup(m => m.ExpressionEvaluate("4 * 2")).Returns(8);

            if (isValid)
            {
                Assert.AreEqual(8.0, _uut.Eval(expression), 1e-9);
                _evaluator.Verify(m => m.ExpressionEvaluate(expression), Times.Once());
            }
            else
            {
                Assert.ThrowsExactly<ArgumentException>(() => _uut.Eval(expression));
                _evaluator.Verify(m => m.ExpressionEvaluate(It.IsAny<string>()), Times.Never());
            }

            _evaluator.Verify(m => m.ExpressionValidate(expression), Times.Once());
        }

        [TestMethod]
        public void Eval_ResultOutOfRange_ThrowsArgumentOutOfRangeException()
        {
            const string expression = "1000000000000 * 2";
            _evaluator.Setup(m => m.ExpressionEvaluate(expression)).Returns(2e12);

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _uut.Eval(expression));

            _evaluator.Verify(m => m.ExpressionValidate(expression), Times.Once());
            _evaluator.Verify(m => m.ExpressionEvaluate(expression), Times.Once());
        }

        [TestMethod]
        public void Eval_WithoutEvaluator_ThrowsInvalidOperationException()
        {
            var uut = new Calculator(Mock.Of<IExchangeRateProvider>());

            Assert.ThrowsExactly<InvalidOperationException>(() => uut.Eval("2 + 3"));
        }
    }
}
