using CalculatorTest.Services.Implementations;
using CalculatorTest.Services.Interfaces;

namespace CalculatorTest.Services.Tests
{
    public class SimpleCalculatorTests
    {
        private readonly SimpleCalculator _Calculator = new();

        [Theory]
        [InlineData(2, 3, 5)]
        [InlineData(0, 0, 0)]
        [InlineData(-1, 1, 0)]
        [InlineData(-5, -10, -15)]
        [InlineData(int.MaxValue, 0, int.MaxValue)]
        public void Add_VariousInputs_ReturnsCorrectSum(int input, int amount, int expectedSum)
        {
            //Act
            var result = _Calculator.Add(input, amount);

            //Assert
            Assert.Equal(expectedSum, result);
        }

        [Theory]
        [InlineData(5, 3, 2)]
        [InlineData(0, 0, 0)]
        [InlineData(-5, -3, -2)]
        [InlineData(-5, 3, -8)]
        public void Subtract_VariousInputs_ReturnsCorrectDifference(int input, int amount, int expectedDifference)
        {
              //Act
            var result = _Calculator.Subtract(input, amount);

            //Assert
            Assert.Equal(expectedDifference, result);
        }

        [Fact]
        public void Add_WhenResultOverflowsInt_ThrowsOverflowException()
        {
            Assert.Throws<OverflowException>(() => _Calculator.Add(int.MaxValue, 1));
        }

        [Fact]
        public void Subtract_WhenResultUnderflowsInt_ThrowsOverflowException()
        {
            Assert.Throws<OverflowException>(() => _Calculator.Subtract(int.MinValue, 1));
        }
    }
}
