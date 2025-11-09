namespace StringCalculator;

public class NumberParser
{
    public int Parse(string number)
    {
        if (string.IsNullOrWhiteSpace(number))
        {
            throw new ArgumentException("Cannot parse empty or whitespace string", nameof(number));
        }

        return int.Parse(number);
    }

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

