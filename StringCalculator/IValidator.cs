namespace StringCalculator;

/// <summary>
/// Interface for number validators.
/// Implements the Strategy pattern and Open/Closed Principle.
/// Open for extension (new validators), closed for modification.
/// </summary>
public interface IValidator
{
    /// <summary>
    /// Validates an array of numbers according to specific business rules.
    /// </summary>
    /// <param name="numbers">The numbers to validate</param>
    /// <exception cref="ArgumentException">Thrown when validation fails</exception>
    void Validate(int[] numbers);
}
