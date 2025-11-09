namespace StringCalculator;

public class StringCalculator
{
    private readonly int _defaultValue;
    private readonly NumberParser _parser;
    private readonly IValidator _validator;
    private readonly DelimiterExtractor _delimiterExtractor;
    private readonly char[] _defaultDelimiters;
    private const int MaxAllowedNumber = 1000;

    public StringCalculator()
    {
        _defaultValue = 0;
        _parser = new NumberParser();
        _validator = new NegativeNumberValidator();
        _delimiterExtractor = new DelimiterExtractor();
        _defaultDelimiters = [',', '\n'];
    }

    /// <summary>
    /// Adds numbers from a string input.
    /// Supports empty strings, single numbers, multiple numbers with delimiters,
    /// and custom delimiter definitions.
    /// </summary>
    /// <param name="numbers">
    /// String containing numbers. Can be:
    /// - Empty string (returns 0)
    /// - Single number: "5"
    /// - Multiple numbers with default delimiters: "1,2,3" or "1\n2,3"
    /// - Custom delimiter format: "//[delimiter]\n[numbers]" (e.g., "//;\n1;2")
    /// </param>
    /// <returns>Sum of all valid numbers</returns>
    /// <exception cref="ArgumentException">Thrown when negative numbers are present</exception>
    public int Add(string numbers)
    {
        if (IsEmptyInput(numbers))
        {
            return GetDefaultValue();
        }

        // Check if custom delimiter is defined
        if (_delimiterExtractor.HasCustomDelimiter(numbers))
        {
            return ProcessWithCustomDelimiter(numbers);
        }

        // Use default delimiters
        var tokenizer = new Tokenizer(_defaultDelimiters);
        return tokenizer.ContainsDelimiter(numbers)
            ? SumNumbers(numbers, tokenizer)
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

    /// <summary>
    /// Processes input with custom delimiter format: //[delimiter]\n[numbers]
    /// </summary>
    /// <param name="input">The input string with custom delimiter</param>
    /// <returns>Sum of the numbers</returns>
    private int ProcessWithCustomDelimiter(string input)
    {
        var (customDelimiter, numbersString) = _delimiterExtractor.Extract(input);

        // Create tokenizer with custom delimiter plus defaults for mixed scenarios
        var delimiters = new[] { customDelimiter };
        var tokenizer = new Tokenizer(delimiters);

        return SumNumbers(numbersString, tokenizer);
    }

    private int SumNumbers(string numbers, Tokenizer tokenizer)
    {
        var tokens = tokenizer.Tokenize(numbers);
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
