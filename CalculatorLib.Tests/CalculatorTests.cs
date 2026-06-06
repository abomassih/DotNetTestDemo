using CalculatorLib;
using Xunit;

namespace CalculatorLib.Tests;

public class CalculatorTests
{
    [Fact]
    public void Add_Should_Return_5()
    {
        // Arrange
        var calculator = new Calculator();

        // Act
        var result = calculator.Add(2, 3);

        // Assert
        Assert.Equal(4, result);
    }
}