namespace StringCalculator;

public class StringCalculator
{
    private readonly int _defaultValue;

    public StringCalculator()
    {
        _defaultValue = 0;
    }

    public int Add(string numbers)
    {
        if (IsEmptyInput(numbers))
        {
            return GetDefaultValue();
        }
        
        return ParseSingleNumber(numbers);
    }

    private bool IsEmptyInput(string input)
    {
        return string.IsNullOrWhiteSpace(input);
    }

    private int GetDefaultValue()
    {
        return _defaultValue;
    }

    private int ParseSingleNumber(string number)
    {
        return int.Parse(number);
    }
}