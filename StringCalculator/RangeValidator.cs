namespace StringCalculator;

/// <summary>
/// Example validator that checks if numbers are within a valid range.
/// Demonstrates the Strategy pattern extensibility.
/// </summary>
public class RangeValidator : IValidator
{
    private readonly int _min;
    private readonly int _max;

    /// <summary>
    /// Initializes a new instance of RangeValidator with min and max bounds.
    /// </summary>
    /// <param name="min">Minimum allowed value (inclusive)</param>
    /// <param name="max">Maximum allowed value (inclusive)</param>
    public RangeValidator(int min, int max)
    {
        _min = min;
        _max = max;
    }

    /// <summary>
    /// Validates that all numbers are within the specified range.
    /// </summary>
    /// <param name="numbers">The numbers to validate</param>
    /// <exception cref="ArgumentException">
    /// Thrown when numbers are outside the valid range
    /// </exception>
    public void Validate(int[] numbers)
    {
        // Find all numbers outside the valid range
        var outOfRange = numbers.Where(n => n < _min || n > _max).ToArray();

        // Guard clause: If all numbers are in range, validation passes
        if (!outOfRange.Any())
            return;

        // Build error message and throw exception
        var outOfRangeList = string.Join(", ", outOfRange);
        throw new ArgumentException($"Numbers out of range [{_min}, {_max}]: {outOfRangeList}");
    }
}
