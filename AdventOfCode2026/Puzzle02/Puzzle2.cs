namespace AdventOfCode2026.Puzzle2;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public static class Puzzle2er
{
    /// <summary>Colour letter → value: r=0, o=1, y=2, g=3, b=4, v=5.</summary>
    public static readonly IReadOnlyDictionary<char, int> ColorValues = new Dictionary<char, int>
    {
        ['r'] = 0,
        ['o'] = 1,
        ['y'] = 2,
        ['g'] = 3,
        ['b'] = 4,
        ['v'] = 5,
    };

    /// <summary>The input is a single string; trim the trailing newline the input files end with.</summary>
    public static string Parse(string input) => input.Trim();

    /// <summary>
    /// The waypoints repeat roygbv forever and the robot starts on r. Each instruction moves it
    /// to the very next waypoint of that color, so every step travels 1–6.
    /// </summary>
    public static Puzzle2Result Part1(string program)
    {
        var position = ColorValues['r'];
        var steps = new List<int>(program.Length);

        foreach (var color in program)
        {
            var target = ColorValues[color];
            var distance = Mod(target - position - 1, ColorValues.Count) + 1;
            steps.Add(distance);
            position = target;
        }

        return new(steps.Sum(), steps);
    }

    // TODO: solve part 2.
    public static Puzzle2Result Part2(string program) => new(0, []);

    private static int Mod(int value, int modulus) => ((value % modulus) + modulus) % modulus;
}

/// <summary>
/// Answer for one part, plus whatever context is useful in the UI's debug view and test failure messages.
/// </summary>
/// <param name="Answer">total distance travelled</param>
/// <param name="Steps">distance travelled for each instruction</param>
public record Puzzle2Result(long Answer, IReadOnlyList<int> Steps)
{
    public override string ToString() => JsonSerializer.Serialize(new { Answer, Steps });
}