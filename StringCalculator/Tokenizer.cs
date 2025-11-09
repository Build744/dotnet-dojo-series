namespace StringCalculator;

public class Tokenizer
{
    private readonly char[] _delimiters;

    public Tokenizer(char[] delimiters)
    {
        _delimiters = delimiters ?? throw new ArgumentNullException(nameof(delimiters));
    }

    /// <summary>
    /// Checks if the input string contains any of the configured delimiters.
    /// </summary>
    /// <param name="input">The string to check</param>
    /// <returns>True if at least one delimiter is found, false otherwise</returns>
    public bool ContainsDelimiter(string input)
    {
        return !string.IsNullOrWhiteSpace(input) && _delimiters.Any(input.Contains);
    }

    /// <summary>
    /// Splits a string into tokens using the configured delimiters.
    /// Empty entries are automatically removed from the result.
    /// </summary>
    /// <param name="input">The string to tokenize</param>
    /// <returns>An array of tokens (non-empty strings)</returns>
    public string[] Tokenize(string input)
    {
        return string.IsNullOrWhiteSpace(input)
            ? []
            : input.Split(_delimiters, StringSplitOptions.RemoveEmptyEntries);
    }
}
