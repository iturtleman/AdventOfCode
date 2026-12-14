namespace AdventOfCode2026.Puzzle9;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public static class Puzzle9er
{
    /// <summary>
    /// An obstruction: no trace can pass through it.
    /// </summary>
    public const char Obstruction = '#';

    /// <summary>
    /// A damaged trace: a trace belongs here, but its shape is unknown.
    /// </summary>
    public const char Damaged = '.';

    public static readonly Position<int> Up = new(0, -1);

    public static readonly Position<int> Down = new(0, 1);

    public static readonly Position<int> Left = new(-1, 0);

    public static readonly Position<int> Right = new(1, 0);

    /// <summary>
    /// The two neighbours each trace shape connects to. Y grows down, so <see cref="Up"/> is (0, −1).
    /// </summary>
    public static readonly IReadOnlyDictionary<char, IReadOnlyList<Position<int>>> Connections =
        new Dictionary<char, IReadOnlyList<Position<int>>>
        {
            ['|'] = [Up, Down],
            ['-'] = [Left, Right],
            ['F'] = [Down, Right],
            ['7'] = [Down, Left],
            ['L'] = [Up, Right],
            ['J'] = [Up, Left],
        };

    /// <summary>
    /// How long each trace shape takes to print, in microseconds.
    /// </summary>
    public static readonly IReadOnlyDictionary<char, long> PrintTimes = new Dictionary<char, long>
    {
        ['|'] = 2,
        ['-'] = 3,
        ['F'] = 5,
        ['7'] = 7,
        ['L'] = 11,
        ['J'] = 13,
    };

    /// <summary>
    /// The board; (0,0) is the top-left, X grows right, Y grows down.
    /// </summary>
    public static Grid<char> Parse(string input)
    {
        return new Grid<char>(input
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .SelectMany((line, y) => line.Select((value, x) => new GridData<char>
            {
                Position = new Position<int>(x, y),
                Value = value,
            })));
    }

    /// <summary>
    /// TODO: part 1 rules.
    /// </summary>
    public static Puzzle9Result Part1(Grid<char> grid)
    {
        return new Puzzle9Result
        {
            Answer = 0,
            Grid = grid.ToString(),
        };
    }

    /// <summary>
    /// TODO: part 2 rules.
    /// </summary>
    public static Puzzle9Result Part2(Grid<char> grid)
    {
        return new Puzzle9Result
        {
            Answer = 0,
            Grid = grid.ToString(),
        };
    }
}

/// <summary>
/// Answer for one part, plus whatever context is useful in the UI's debug view and test failure messages.
/// </summary>
public record Puzzle9Result
{
    public required long Answer { get; init; }

    /// <summary>
    /// The board the answer was worked out on.
    /// </summary>
    public required string Grid { get; init; }

    public override string ToString() => JsonSerializer.Serialize(new { Answer, Grid });
}
