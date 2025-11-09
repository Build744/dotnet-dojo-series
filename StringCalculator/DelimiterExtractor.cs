namespace StringCalculator;

public class DelimiterExtractor
{
    private const string CustomDelimiterPrefix = "//";
    private const char DelimiterSeparator = '\n';

    /// <summary>
    /// Checks if the input contains a custom delimiter definition.
    /// </summary>
    /// <param name="input">The input string to check</param>
    /// <returns>True if custom delimiter is present, false otherwise</returns>
    public bool HasCustomDelimiter(string input)
    {
        return !string.IsNullOrWhiteSpace(input) && input.StartsWith(CustomDelimiterPrefix);
    }

    /// <summary>
    /// Extracts the custom delimiter and the actual numbers string.
    /// </summary>
    /// <param name="input">Input in format: //[delimiter]\n[numbers]</param>
    /// <returns>Tuple containing the custom delimiter and the numbers string</returns>
    public (char delimiter, string numbers) Extract(string input)
    {
        if (!HasCustomDelimiter(input))
        {
            throw new ArgumentException(
                "Input does not contain custom delimiter format",
                nameof(input)
            );
        }

        // Find the position of the newline separator
        var separatorIndex = input.IndexOf(DelimiterSeparator);

        if (separatorIndex == -1)
        {
            throw new ArgumentException(
                "Invalid custom delimiter format. Expected: //[delimiter]\\n[numbers]",
                nameof(input)
            );
        }

        // Extract delimiter: skip "//" and take the character(s) before "\n"
        var delimiterSection = input.Substring(
            CustomDelimiterPrefix.Length,
            separatorIndex - CustomDelimiterPrefix.Length
        );

        if (string.IsNullOrEmpty(delimiterSection))
        {
            throw new ArgumentException("Delimiter cannot be empty", nameof(input));
        }

        var customDelimiter = delimiterSection[0];

        // Extract numbers: everything after the newline
        var numbersString = input.Substring(separatorIndex + 1);

        return (customDelimiter, numbersString);
    }
}
