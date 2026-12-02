using System.Text.RegularExpressions;

namespace AdventOfCode2024;

public static class StringExtensions
{

    public static string Reverse(this string s)
    {
        return new string(s.ToArray().Reverse().ToArray());
    }

    public static string[] SplitCleanLines(this string s, string delimiter = "\n")
    {
        return s.Trim()
            .Split(delimiter, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .ToArray();
    }
}
