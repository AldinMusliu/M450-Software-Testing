using Moq;
using MoqedCalculator;

namespace MoqedCalculatorTest
{
    [TestClass]
    public sealed class CollectDataFromTests
    {
        private delegate bool GetValueCallback(out int value);

        private Mock<IDataService> _dataService = null!;
        private Calculator _uut = null!;

        [TestInitialize]
        public void Setup()
        {
            _dataService = new Mock<IDataService>();
            _uut = new Calculator(Mock.Of<IExchangeRateProvider>());
        }

        [TestCleanup]
        public void Cleanup()
        {
            _dataService.VerifyNoOtherCalls();
        }

        [TestMethod]
        public void CollectDataFrom_NoData_ReturnsZero()
        {
            int first = 0;
            _dataService.Setup(m => m.GetFirst(out first)).Returns(false);

            double result = _uut.CollectDataFrom(_dataService.Object);

            Assert.AreEqual(0.0, result);
            _dataService.Verify(m => m.GetFirst(out It.Ref<int>.IsAny), Times.Once());
            _dataService.Verify(m => m.GetNext(out It.Ref<int>.IsAny), Times.Never());
        }

        [TestMethod]
        public void CollectDataFrom_OneValue_ReturnsValue()
        {
            int first = 7;
            int next = 0;
            _dataService.Setup(m => m.GetFirst(out first)).Returns(true);
            _dataService.Setup(m => m.GetNext(out next)).Returns(false);

            double result = _uut.CollectDataFrom(_dataService.Object);

            Assert.AreEqual(7.0, result);
            _dataService.Verify(m => m.GetFirst(out It.Ref<int>.IsAny), Times.Once());
            _dataService.Verify(m => m.GetNext(out It.Ref<int>.IsAny), Times.Once());
        }

        [TestMethod]
        public void CollectDataFrom_SequenceOfSameValues_ReturnsSum()
        {
            int first = 5;
            int next = 3;
            _dataService.Setup(m => m.GetFirst(out first)).Returns(true);
            _dataService.SetupSequence(m => m.GetNext(out next))
                .Returns(true)
                .Returns(true)
                .Returns(false);

            double result = _uut.CollectDataFrom(_dataService.Object);

            Assert.AreEqual(11.0, result);
            _dataService.Verify(m => m.GetFirst(out It.Ref<int>.IsAny), Times.Once());
            _dataService.Verify(m => m.GetNext(out It.Ref<int>.IsAny), Times.Exactly(3));
            _dataService.Verify(m => m.Open(It.IsAny<string>()), Times.Never());
            _dataService.Verify(m => m.Close(), Times.Never());
        }

        [TestMethod]
        public void CollectDataFrom_DifferentValues_ReturnsSum()
        {
            int first = 1;
            var nextValues = new Queue<int>(new[] { -2, 3, 4 });
            _dataService.Setup(m => m.GetFirst(out first)).Returns(true);
            _dataService.Setup(m => m.GetNext(out It.Ref<int>.IsAny))
                .Returns(new GetValueCallback((out int value) =>
                {
                    if (nextValues.Count == 0)
                    {
                        value = 0;
                        return false;
                    }

                    value = nextValues.Dequeue();
                    return true;
                }));

            double result = _uut.CollectDataFrom(_dataService.Object);

            Assert.AreEqual(6.0, result);
            _dataService.Verify(m => m.GetFirst(out It.Ref<int>.IsAny), Times.Once());
            _dataService.Verify(m => m.GetNext(out It.Ref<int>.IsAny), Times.Exactly(4));
        }

        [TestMethod]
        public void CollectDataFrom_SumOutOfRange_ThrowsArgumentOutOfRangeException()
        {
            int first = int.MaxValue;
            _dataService.Setup(m => m.GetFirst(out first)).Returns(true);
            _dataService.Setup(m => m.GetNext(out It.Ref<int>.IsAny))
                .Returns(new GetValueCallback((out int value) =>
                {
                    value = int.MaxValue;
                    return true;
                }));

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _uut.CollectDataFrom(_dataService.Object));

            _dataService.Verify(m => m.GetFirst(out It.Ref<int>.IsAny), Times.Once());
            _dataService.Verify(m => m.GetNext(out It.Ref<int>.IsAny), Times.AtLeastOnce());
        }

        [TestMethod]
        public void CollectDataFrom_Null_ThrowsArgumentNullException()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() => _uut.CollectDataFrom(null!));
        }
    }
}
