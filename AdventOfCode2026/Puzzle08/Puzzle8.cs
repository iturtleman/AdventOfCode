namespace AdventOfCode2026.Puzzle8;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;

public static class Puzzle08er
{
    /// <summary>
    /// "Key: value" lines: Seed, Password start, Password length.
    /// </summary>
    public static Puzzle08Input Parse(string input)
    {
        var values = input
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(line => line.Split(':', 2, StringSplitOptions.TrimEntries))
            .ToDictionary(parts => parts[0], parts => parts[1]);

        return new Puzzle08Input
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
    public static Puzzle08Result Part1(string seed, int startPos, int passwordLength)
    {
        var passwordRoot = ExpoundPasswordFromBasePart1(seed, startPos, passwordLength);

        return new Puzzle08Result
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
    /// How far the security protocol change moves the password start.
    /// </summary>
    public const long Part2StartOffset = 100_000_000_000_000;

    /// <summary>
    /// As part 1, but the password starts <see cref="Part2StartOffset"/> further on, far past any string that could
    /// be built, so each character is traced back to the seed with <see cref="CharAt"/> instead.
    /// </summary>
    public static Puzzle08Result Part2(string seed, int startPos, int passwordLength)
    {
        var start = startPos - 1 + Part2StartOffset;
        var res = CalculatePart2(seed, passwordLength, start);
        return new Puzzle08Result
        {
            Answer = res,
            Seed = seed,
            StartPos = startPos,
            PasswordLength = passwordLength,
        };
    }

    public static string CalculatePart2(string seed, int passwordLength, long start)
    {
        return new string(Enumerable
            .Range(0, passwordLength)
            .Select(index => CharAt(seed, start + index))
            .ToArray());
    }

    /// <summary>
    /// The character at 0-based <paramref name="position"/> of the fully grown string, without building it.
    /// <para>
    /// Round <c>r</c> (from 1) appends the reverse of the <c>r</c> characters starting at index <c>r − 1</c>, so
    /// after round <c>r</c> the string is <code>seed.Length + r(r + 1)/2</code> long. Character <c>j</c> of round
    /// <c>r</c>'s block is a copy of index <code>(r − 1) + (r − 1 − j)</code>, which is roughly the square root of
    /// <paramref name="position"/>, so a handful of steps reach the seed.
    /// </para>
    /// </summary>
    /// <param name="seed">Password Seed</param>
    /// <param name="position">position of the character we are looking for</param>
    public static char CharAt(string seed, long position)
    {
        return position < seed.Length
            // position is within seed => our answer
            ? seed[(int)position]
            // have to iterate the algorithm to get the reduced character
            : CharAt(seed, ReduceToSeedCharacter(position - seed.Length));
    }

    /// <summary>
    /// Iterate the algoritm until we get an index contained within <see cref="seed"/>
    /// </summary>
    /// <param name="locationInPreviousLoop">The index of the character in the previous loop, which is the current loop's block.</param>
    private static long ReduceToSeedCharacter(long locationInPreviousLoop)
    {
        // round where the answer is found
        var round = RoundOf(locationInPreviousLoop);
        // expand to the round and seek to the specific character within the round's block, which is a copy of a character from the previous loop
        var locationWithinCurrentRound = locationInPreviousLoop - HowManyCharactersAddedPerRound(round - 1);

        /// the actual algorithm that "gets the reversed string"
        /// basically  In round  <c>r</c>, cursor is  <c>r − 1</c> and  <c>i</c> is  <c>r</c>. So round  <c>r</c> reads  <c>r</c> letters starting at index  <c>r − 1</c>:
        /// <code>
        /// first index read: r − 1
        /// last index read: (r − 1) +(r − 1) = 2r − 2
        /// </code>
        /// The second <c>r − 1</c> is there because <c>r</c> letters starting at <c>s</c> end at <c>s + r − 1</c>, not <c>s + r</c>.
        /// Each step forward in the block is one step back in the source, so letter j is a copy of index <c>(2r − 2) − j</c>.
        /// Note: without the reversal it would be <c>(r − 1) + j</c>.
        return 2 * round - 2 - locationWithinCurrentRound;
    }

    /// <summary>
    /// The round r whose block holds the character.
    /// 
    /// Because the length added grows by 1 each round the total string length is effectively quadratic
    /// 
    /// The 8 comes from the quadratic formula. RoundOf needs to know how many rounds fit before position m (the code's pastSeed). That means solving "the first r rounds add m letters" for r:
    /// <code>
    /// r(r + 1)/2 = m
    /// r² + r = 2m
    /// r² + r − 2m = 0
    /// </code>
    /// 
    /// This is a quadratic with a = 1, b = 1, c = −2m. The formula r = (−b + √(b² − 4ac)) / 2a gives:
    /// 
    /// <code>
    /// b² − 4ac = 1 − 4·1·(−2m) = 1 + 8m
    /// r = (−1 + √(1 + 8m)) / 2
    /// </code>
    /// 
    /// So the 8 is the 4 from 4ac times the 2 that came from clearing the /2 in r(r + 1)/2.
    /// 
    /// How the code uses it:
    /// <code>
    /// var round = (long)((Math.Sqrt(8.0 * pastSeed + 1) - 1) / 2) + 1;
    /// </code>
    /// 
    /// The formula usually gives a fraction. Truncating it with (long) gives the number of rounds that fully fit before pastSeed.
    /// The letter is in the next round, hence the + 1.
    /// </summary>
    private static long RoundOf(long pastSeed)
    {
        // the square root estimate can be one out either way at this size, so check its neighbours too
        // yes purposefully truncate
        var estimate = (long)((Math.Sqrt(8.0 * pastSeed + 1) - 1) / 2) + 1;
        var round = new[] { estimate - 1, estimate, estimate + 1 }
            .First(round => HowManyCharactersAddedPerRound(round - 1) <= pastSeed
                && pastSeed < HowManyCharactersAddedPerRound(round));
        return round;
    }

    /// <summary>
    /// 1 + 2 + … + <paramref name="n"/>: how many characters the first n rounds add.
    /// </summary>
    private static long HowManyCharactersAddedPerRound(long n) => n * (n + 1) / 2;
}

/// <summary>
/// The puzzle input: the seed to grow, and where in the grown string the password sits.
/// </summary>
public record Puzzle08Input
{
    public required string Seed { get; init; }

    public required int StartPos { get; init; }

    public required int PasswordLength { get; init; }
}

/// <summary>
/// Answer for one part, plus whatever context is useful in the UI's debug view and test failure messages.
/// </summary>
public record Puzzle08Result
{
    public required string Answer { get; init; }

    public required string Seed { get; init; }

    public required int StartPos { get; init; }

    public required int PasswordLength { get; init; }

    public override string ToString() => JsonSerializer.Serialize(new { Answer, Seed, StartPos, PasswordLength });
}
