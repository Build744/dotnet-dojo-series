namespace StringCalculator;

public class StringCalculator
{
    private readonly int _defaultValue;
    private readonly char _defaultDelimiter;
    private readonly NumberParser _parser;

    public StringCalculator()
    {
        _defaultValue = 0;
        _defaultDelimiter = ',';
        _parser = new NumberParser();
    }

    public int Add(string numbers)
    {
        if (IsEmptyInput(numbers))
        {
            return GetDefaultValue();
        }

        if (ContainsDelimiter(numbers))
        {
            return SumNumbers(numbers);
        }
        
        return ParseSingleNumber(numbers);
    }

    private static bool IsEmptyInput(string input)
    {
        return string.IsNullOrWhiteSpace(input);
    }

    private int GetDefaultValue()
    {
        return _defaultValue;
    }

    private bool ContainsDelimiter(string input)
    {
        return input.Contains(_defaultDelimiter);
    }

    private int SumNumbers(string numbers)
    {
        var parts = SplitByDelimiter(numbers);
        var parsedNumbers = _parser.ParseMultiple(parts);
        return CalculateSum(parsedNumbers);
    }

    private string[] SplitByDelimiter(string numbers)
    {
        return numbers.Split(_defaultDelimiter);
    }

    private static int CalculateSum(int[] numbers)
    {
        return numbers.Sum();
    }

    private int ParseSingleNumber(string number)
    {
        return _parser.Parse(number);
    }
}