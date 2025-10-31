using Xunit;
using ArithmeticLib;

namespace ArithmeticLib.Tests
{
    public class ArithmeticTests
    {
        private readonly ArithmeticLib _calc;

        public ArithmeticTests()
        {
            _calc = new ArithmeticLib();
        }

        [Fact]
        public void SumOfTwoNumbers_ShouldReturnCorrectSum()
        {
            var result = _calc.SumOfTwoNumbers(5, 7);
            Assert.Equal(12, result);
        }

        [Fact]
        public void DifferenceOfTwoNumbers_ShouldReturnCorrectDifference()
        {
            var result = _calc.DifferenceOfTwoNumbers(10, 4);
            Assert.Equal(6, result);
        }

        [Fact]
        public void ProductOfTwoNumbers_ShouldReturnCorrectProduct()
        {
            var result = _calc.ProductOfTwoNumbers(6, 5);
            Assert.Equal(30, result);
        }

        [Fact]
        public void DivisionOfTwoNumbers_ShouldReturnCorrectQuotient()
        {
            var result = _calc.DivisionOfTwoNumbers(10, 2);
            Assert.Equal(5, result);
        }

        [Fact]
        public void DivisionOfTwoNumbers_ByZero_ShouldThrowException()
        {
            Assert.Throws<DivideByZeroException>(() => _calc.DivisionOfTwoNumbers(10, 0));
        }
    }
}
