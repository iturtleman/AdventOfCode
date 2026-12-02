namespace AdventOfCode2026.Puzzle2;

using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text.Json;

/// <summary>
/// Waypoint colors, named by their program letter and numbered in the order they repeat along the track.
/// Parse a letter with <c>Enum.Parse&lt;Color&gt;(letter.ToString())</c>.
/// </summary>
public enum Color
{
    r = 0,
    o = 1,
    y = 2,
    g = 3,
    b = 4,
    v = 5,
}

public static class Puzzle2er
{
    private static readonly Color[] Colors = Enum.GetValues<Color>();

    /// <summary>The input is a single string; trim the trailing newline the input files end with.</summary>
    public static string Parse(string input) => input.Trim();

    /// <summary>
    /// The waypoints repeat roygbv forever and the robot starts on r. Each instruction moves it
    /// to the very next waypoint of that color, so every step travels 1–6.
    /// </summary>
    public static Puzzle2Result Part1(string program)
    {
        var position = Color.r;
        var steps = new List<int>(program.Length);

        foreach (var letter in program)
        {
            var target = Enum.Parse<Color>(letter.ToString());
            steps.Add(Distance(position, target));
            position = target;
        }

        return new(steps.Sum(), steps, program);
    }

    /// <summary>
    /// Rearrange the program so every move goes as far as possible, then run it as in part 1.
    /// </summary>
    public static Puzzle2Result Part2(string program) => Part1(RearrangeToLongestPath(program));

    /// <summary>
    /// Greedy: from the current waypoint, always take the remaining color that travels furthest.
    /// Every color is a different distance away, so there are never ties.
    /// </summary>
    public static string RearrangeToLongestPath(string program)
    {
        // see what all letters we have to work with
        var remaining = program.Select(letter => Enum.Parse<Color>(letter.ToString()))
            .GroupBy(a => a)
            .ToDictionary(grp => grp.Key, grp => grp.Count());

        var position = Color.r;
        var rearranged = new Color[program.Length];
        for (var i = 0; i < rearranged.Length; i++)
        {
            var target = Colors
                // only consider colors that are still available
                .Where(c => remaining.TryGetValue(c, out var v) && v > 0)
                .MaxBy(c => Distance(position, c));

            remaining[target]--;
            position = rearranged[i] = target;
        }

        return string.Join(string.Empty, rearranged);
    }

    /// <summary>Distance from one waypoint to the very next waypoint of the target color: 1–6.</summary>
    private static int Distance(Color from, Color to) => Mod(to - from - 1, Colors.Length) + 1;

    private static int Mod(int value, int modulus) => ((value % modulus) + modulus) % modulus;
}

/// <summary>
/// Answer for one part, plus whatever context is useful in the UI's debug view and test failure messages.
/// </summary>
/// <param name="Answer">total distance travelled</param>
/// <param name="Steps">distance travelled for each instruction</param>
/// <param name="Program">the program that was run (rearranged, for part 2)</param>
public record Puzzle2Result(long Answer, IReadOnlyList<int> Steps, string Program)
{
    public override string ToString() => JsonSerializer.Serialize(new { Answer, Program, Steps });
}