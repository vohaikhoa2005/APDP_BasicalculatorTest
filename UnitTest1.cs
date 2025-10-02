namespace BasicaculatorTest
{
    public class UnitTest1
    {
        [Theory]
        [InlineData(5, 3, 8)]
        [InlineData(-5, -3, -8)]
        [InlineData(5, -3, 2)]
        public void Add_ShouldReturnCorrectSum(double a, double b, double expected)
        {
            // Arrange
            var calculator = new Basicalculator.Calculator();
            // Act
            var result = calculator.Add(a, b);
            // Assert
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(5, 3, 2)]
        [InlineData(-5, -3, -2)]
        [InlineData(5, -3, 8)]

        public void Subtract_ShouldReturnCorrectDifference(double a, double b, double expected)
        {
            // Arrange
            var calculator = new Basicalculator.Calculator();
            // Act
            var result = calculator.Subtract(a, b);
            // Assert
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(5, 3, 15)]
        [InlineData(-5, -3, 15)]
        [InlineData(5, -3, -15)]
        public void Multiply_ShouldReturnCorrectProduct(double a, double b, double expected)
        {
            // Arrange
            var calculator = new Basicalculator.Calculator();
            // Act
            var result = calculator.Multiply(a, b);
            // Assert
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(6, 3, 2)]
        [InlineData(-6, -3, 2)]
        [InlineData(6, -3, -2)]

        public void Divide_ShouldReturnCorrectQuotient(double a, double b, double expected)
        {
            // Arrange
            var calculator = new Basicalculator.Calculator();
            // Act
            var result = calculator.Divide(a, b);
            // Assert
            Assert.Equal(expected, result);
        }


    }
}