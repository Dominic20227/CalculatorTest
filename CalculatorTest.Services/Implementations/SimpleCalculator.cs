using CalculatorTest.Services.Interfaces;

namespace CalculatorTest.Services.Implementations
{
    public class SimpleCalculator : ISimpleCalculator
    {
        public SimpleCalculator() { }

        public int Add(int start, int amount)
        {
            //Ensures overflow exception occurs when value exceeds int.MaxValue
            var sum = checked(start + amount); 

            return sum;
        }

        public int Subtract(int start, int amount)
        {
            var sum = checked(start - amount);

            return sum;
        }
    }
}
