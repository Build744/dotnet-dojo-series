namespace StringCalculator;

/// <summary>
/// Composite validator that applies multiple validation strategies.
/// Demonstrates the Strategy pattern combined with Composite pattern.
/// </summary>
public class CompositeValidator : IValidator
{
    private readonly IValidator[] _validators;

    /// <summary>
    /// Initializes a new instance of CompositeValidator with multiple validators.
    /// </summary>
    /// <param name="validators">Array of validators to apply</param>
    public CompositeValidator(params IValidator[] validators)
    {
        _validators = validators ?? throw new ArgumentNullException(nameof(validators));
    }

    /// <summary>
    /// Validates numbers using all configured validators in sequence.
    /// If any validator fails, the exception is propagated immediately.
    /// </summary>
    /// <param name="numbers">The numbers to validate</param>
    /// <exception cref="ArgumentException">
    /// Thrown when any validator fails
    /// </exception>
    public void Validate(int[] numbers)
    {
        // Apply each validation strategy in order
        foreach (var validator in _validators)
        {
            validator.Validate(numbers);
        }
    }
}
