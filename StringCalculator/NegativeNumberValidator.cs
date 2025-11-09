namespace StringCalculator;

public class NegativeNumberValidator : IValidator
{
    /// <summary>
    /// Validates that no negative numbers are present in the array.
    /// </summary>
    /// <param name="numbers">The numbers to validate</param>
    /// <exception cref="ArgumentException">
    /// Thrown when negative numbers are found, with a message listing all negatives
    /// </exception>
    public void Validate(int[] numbers)
    {
        // Filter all negative numbers using LINQ
        var negatives = numbers.Where(n => n < 0).ToArray();

        // If any negatives exist, throw an exception with the complete list
        if (negatives.Length == 0)
        {
            return;
        }
        var negativesList = string.Join(", ", negatives);
        throw new ArgumentException($"Negatives not allowed: {negativesList}");
    }
}
