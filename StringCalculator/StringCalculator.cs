namespace StringCalculator;

public class StringCalculator
{
    private readonly int _defaultValue;
    private readonly NumberParser _parser;
    private readonly Tokenizer _tokenizer;
    private readonly IValidator _validator;
    private const int MaxAllowedNumber = 1000;

    public StringCalculator()
    {
        _defaultValue = 0;
        _parser = new NumberParser();
        _tokenizer = new Tokenizer([',', '\n']);
        _validator = new NegativeNumberValidator();
    }

    public int Add(string numbers)
    {
        if (IsEmptyInput(numbers))
        {
            return GetDefaultValue();
        }

        return _tokenizer.ContainsDelimiter(numbers)
            ? SumNumbers(numbers)
            : ParseSingleNumber(numbers);
    }

    private static bool IsEmptyInput(string input)
    {
        return string.IsNullOrWhiteSpace(input);
    }

    private int GetDefaultValue()
    {
        return _defaultValue;
    }

    private int SumNumbers(string numbers)
    {
        var tokens = _tokenizer.Tokenize(numbers);
        var parsedNumbers = _parser.ParseMultiple(tokens);
        _validator.Validate(parsedNumbers);

        var validNumbers = FilterValidNumbers(parsedNumbers);
        return CalculateSum(validNumbers);
    }

    /// <summary>
    /// Filters out numbers greater than the maximum allowed value.
    /// Uses LINQ for clean and declarative filtering.
    /// </summary>
    /// <param name="numbers">The numbers to filter</param>
    /// <returns>Array of numbers that are less than or equal to the maximum allowed</returns>
    private static int[] FilterValidNumbers(int[] numbers)
    {
        return numbers.Where(n => n <= MaxAllowedNumber).ToArray();
    }

    private static int CalculateSum(int[] numbers)
    {
        return numbers.Sum();
    }

    private int ParseSingleNumber(string number)
    {
        var parsed = _parser.Parse(number);
        _validator.Validate([parsed]);

        return parsed;
    }
}
