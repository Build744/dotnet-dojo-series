namespace StringCalculator;

public class StringCalculator
{
    private readonly int _defaultValue;
    private readonly char _defaultDelimiter;

    public StringCalculator()
    {
        _defaultValue = 0;
        _defaultDelimiter = ',';
    }

    public int Add(string numbers)
    {
        if (IsEmptyInput(numbers))
        {
            return GetDefaultValue();
        }

        if (numbers.Contains(_defaultDelimiter))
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

    private int SumNumbers(string numbers)
    {
        var parts = numbers.Split(_defaultDelimiter);
        return parts.Sum(part => ParseSingleNumber(part));
    }

    private static int ParseSingleNumber(string number)
    {
        return int.Parse(number);
    }
}