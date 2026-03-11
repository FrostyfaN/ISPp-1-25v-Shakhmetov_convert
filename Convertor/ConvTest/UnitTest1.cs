using System;

namespace ConvTest
{
    public class UnitTest1
    {
        [Fact]
        public void CelsiusToFahrenheit_Zero_Returns32()
        {
            // Arrange
            var converter = new Converter();

            // Act
            double result = converter.CelsiusToFahrenheit(0);

            // Assert
            Assert.Equal(32, result, 2);
        }
        [Fact]
        public void CelsiusToFahrenheit_Negative_ReturnsCorrect()
        {
            // Arrange
            var converter = new Converter();

            // Act
            double result = converter.CelsiusToFahrenheit(-40);

            // Assert
            Assert.Equal(-40, result, 2);
        }
    }
}