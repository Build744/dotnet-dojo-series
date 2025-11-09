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

    [Theory]
    [InlineData("1,2", 3)]
    [InlineData("5,10", 15)]
    [InlineData("20,22", 42)]
    public void Add_TwoNumbers_ReturnsSum(string input, int expected)
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act
        var result = calculator.Add(input);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("1,2,3,4,5", 15)]
    [InlineData("10,20,30", 60)]
    [InlineData("1,1,1,1,1,1,1,1,1,1", 10)]
    [InlineData("100,200,300,400", 1000)]
    public void Add_MultipleNumbers_ReturnsSum(string input, int expected)
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act
        var result = calculator.Add(input);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("1\n2,3", 6)]
    [InlineData("1\n2\n3", 6)]
    [InlineData("10,20\n30", 60)]
    [InlineData("5\n5\n5,5", 20)]
    public void Add_NumbersWithNewLineAndComma_ReturnsSum(string input, int expected)
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act
        var result = calculator.Add(input);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("-1", "Negatives not allowed: -1")]
    [InlineData("-1,2", "Negatives not allowed: -1")]
    [InlineData("1,-2,-3", "Negatives not allowed: -2, -3")]
    [InlineData("-5,-10,-15", "Negatives not allowed: -5, -10, -15")]
    public void Add_NegativeNumbers_ThrowsArgumentException(string input, string expectedMessage)
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => calculator.Add(input));
        Assert.Equal(expectedMessage, exception.Message);
    }

    [Theory]
    [InlineData("2,1001", 2)]
    [InlineData("1000,2", 1002)]
    [InlineData("1001,2", 2)]
    [InlineData("5,10,1500", 15)]
    [InlineData("999,1000,1001", 1999)]
    [InlineData("2000,3000,5", 5)]
    public void Add_NumbersGreaterThan1000_AreIgnored(string input, int expected)
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act
        var result = calculator.Add(input);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("//;\n1;2", 3)]
    [InlineData("//|\n1|2|3", 6)]
    [InlineData("//:\n5:10:15", 30)]
    [InlineData("//.\n100.200.300", 600)]
    [InlineData("//#\n1#2#3#4#5", 15)]
    public void Add_CustomDelimiter_ReturnsSum(string input, int expected)
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act
        var result = calculator.Add(input);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("//;\n1;1001", 1)]
    [InlineData("//|\n5|2000|10", 15)]
    [InlineData("//:\n999:1000:1001", 1999)]
    public void Add_CustomDelimiterWithLargeNumbers_IgnoresNumbersGreaterThan1000(
        string input,
        int expected
    )
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act
        var result = calculator.Add(input);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("//|\n-1|2", "Negatives not allowed: -1")]
    [InlineData("//;\n-5;-10;2", "Negatives not allowed: -5, -10")]
    [InlineData("//#\n1#-2#-3", "Negatives not allowed: -2, -3")]
    public void Add_CustomDelimiterWithNegatives_ThrowsArgumentException(
        string input,
        string expectedMessage
    )
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => calculator.Add(input));
        Assert.Equal(expectedMessage, exception.Message);
    }
}
