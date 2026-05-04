using CalculatorTest.API.Controllers;
using CalculatorTest.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CalculatorTest.API.Tests
{
    public class CalculatorControllerTests
    {
        [Fact]
        public void Add_WhenCalled_ReturnsOkWithValueFromCalculator()
        {
            //Arrange
            var fakeCalculator = new FakeCalculator { AddResult = 42 };
            var controller = new CalculatorController(fakeCalculator);

            //Act
            var result = controller.Add(1, 2);

            //Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(42, okResult.Value);
            Assert.Equal(1, fakeCalculator.LastAddStart);
            Assert.Equal(2, fakeCalculator.LastAddAmount);
        }

        [Fact]
        public void Subtract_WhenCalled_ReturnsOkWithValueFromCalculator()
        {
            //Arrange
            var fakeCalculator = new FakeCalculator { SubtractResult = -1 };
            var controller = new CalculatorController(fakeCalculator);

            //Act
            var result = controller.Subtract(2, 3);

            //Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(-1, okResult.Value);
            Assert.Equal(2, fakeCalculator.LastSubtractStart);
            Assert.Equal(3, fakeCalculator.LastSubtractAmount);
        }

        // Hand-rolled test double. Returns canned values for the controller to
        // wrap, and records the arguments it was called with so the test can
        // assert the controller passed the right parameters through.
        private class FakeCalculator : ISimpleCalculator
        {
            public int AddResult { get; set; }
            public int SubtractResult { get; set; }

            public int LastAddStart { get; private set; }
            public int LastAddAmount { get; private set; }
            public int LastSubtractStart { get; private set; }
            public int LastSubtractAmount { get; private set; }

            public int Add(int start, int amount)
            {
                LastAddStart = start;
                LastAddAmount = amount;
                return AddResult;
            }

            public int Subtract(int start, int amount)
            {
                LastSubtractStart = start;
                LastSubtractAmount = amount;
                return SubtractResult;
            }
        }
    }
}
