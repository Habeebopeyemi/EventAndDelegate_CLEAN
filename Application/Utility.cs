namespace Application;

public static class Utility
{
    public static string Sanitize(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("Input cannot be empty");

        return input.Trim();
    }
}