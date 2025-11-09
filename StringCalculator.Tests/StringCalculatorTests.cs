namespace StringCalculator.Tests;

public class StringCalculatorTests
{
    [Fact]
    public void Add_EmptyString_ReturnsZero()
    {
        // Arrange
        var calculator = new StringCalculator();
        
        // Act
        var result = calculator.Add("");
        
        // Assert
        Assert.Equal(0, result);
    }

    [Theory]
    [InlineData("1", 1)]
    [InlineData("5", 5)]
    [InlineData("42", 42)]
    public void Add_SingleNumber_ReturnsTheNumber(string input, int expected)
    {
        // Arrange
        var calculator = new StringCalculator();
        
        // Act
        var result = calculator.Add(input);
        
        // Assert
        Assert.Equal(expected, result);
    }
}