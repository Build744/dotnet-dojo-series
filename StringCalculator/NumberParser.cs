namespace StringCalculator;

/// <summary>
/// Parser responsible for converting string representations to integers.
/// Implements Single Responsibility Principle by focusing only on parsing logic.
/// </summary>
public class NumberParser
{
    /// <summary>
    /// Parses a single string into an integer.
    /// </summary>
    /// <param name="number">The string representation of a number</param>
    /// <returns>The parsed integer value</returns>
    /// <exception cref="ArgumentException">If the string is empty or whitespace</exception>
    /// <exception cref="FormatException">If the string is not a valid integer</exception>
    public int Parse(string number)
    {
        if (string.IsNullOrWhiteSpace(number))
        {
            throw new ArgumentException("Cannot parse empty or whitespace string", nameof(number));
        }

        return int.Parse(number);
    }

    /// <summary>
    /// Parses multiple strings into an array of integers.
    /// </summary>
    /// <param name="numbers">Array of string representations of numbers</param>
    /// <returns>Array of parsed integer values</returns>
    public int[] ParseMultiple(string[] numbers)
    {
        var result = new int[numbers.Length];

        for (int i = 0; i < numbers.Length; i++)
        {
            result[i] = Parse(numbers[i]);
        }

        return result;
    }
}
