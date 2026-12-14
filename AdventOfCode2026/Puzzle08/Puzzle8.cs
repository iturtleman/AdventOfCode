namespace AdventOfCode2026.Puzzle8;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;

public static class Puzzle8er
{
    /// <summary>
    /// "Key: value" lines: Seed, Password start, Password length.
    /// </summary>
    public static Puzzle8Input Parse(string input)
    {
        var values = input
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(line => line.Split(':', 2, StringSplitOptions.TrimEntries))
            .ToDictionary(parts => parts[0], parts => parts[1]);

        return new Puzzle8Input
        {
            Seed = values["Seed"],
            StartPos = int.Parse(values["Password start"], CultureInfo.InvariantCulture),
            PasswordLength = int.Parse(values["Password length"], CultureInfo.InvariantCulture),
        };
    }

    /// <summary>
    /// Grow the seed until it reaches the password, then read <paramref name="passwordLength"/> characters from
    /// <paramref name="startPos"/>, which counts from 1, not 0.
    /// </summary>
    public static Puzzle8Result Part1(string seed, int startPos, int passwordLength)
    {
        var passwordRoot = ExpoundPasswordFromBasePart1(seed, startPos, passwordLength);

        return new Puzzle8Result
        {
            // the seed alone may already be long enough, so no round runs
            Answer = passwordRoot.LastOrDefault(seed).Substring(startPos - 1, passwordLength),
            Seed = seed,
            StartPos = startPos,
            PasswordLength = passwordLength,
        };
    }

    private static IEnumerable<string> ExpoundPasswordFromBasePart1(string seed, int startPos, int passwordLength)
    {
        var cursor = 0;
        var curr = seed;
        var i = 1;
        while (curr.Length < startPos - 1 + passwordLength)
        {
            curr = ExpoundString(curr, ref cursor, ref i);
            yield return curr;
        }
    }

    public static string ExpoundString(string curr, ref int cursor, ref int i)
    {
        return $"{curr}{new string(curr.Substring(cursor++, i++).Reverse().ToArray())}";
    }

    /// <summary>
    /// TODO: part 2 rules.
    /// </summary>
    public static Puzzle8Result Part2(string seed, int startPos, int passwordLength)
    {
        return new Puzzle8Result
        {
            Answer = string.Empty,
            Seed = seed,
            StartPos = startPos,
            PasswordLength = passwordLength,
        };
    }
}

/// <summary>
/// The puzzle input: the seed to grow, and where in the grown string the password sits.
/// </summary>
public record Puzzle8Input
{
    public required string Seed { get; init; }

    public required int StartPos { get; init; }

    public required int PasswordLength { get; init; }
}

/// <summary>
/// Answer for one part, plus whatever context is useful in the UI's debug view and test failure messages.
/// </summary>
public record Puzzle8Result
{
    public required string Answer { get; init; }

    public required string Seed { get; init; }

    public required int StartPos { get; init; }

    public required int PasswordLength { get; init; }

    public override string ToString() => JsonSerializer.Serialize(new { Answer, Seed, StartPos, PasswordLength });
}
