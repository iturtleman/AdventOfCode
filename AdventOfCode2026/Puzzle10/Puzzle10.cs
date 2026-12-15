namespace AdventOfCode2026.Puzzle10;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public static class Puzzle10er
{
    /// <summary>
    /// A tile robots may move along.
    /// </summary>
    public const char Path = '.';

    /// <summary>
    /// A tile robots must never move onto.
    /// </summary>
    public const char Crystal = '#';

    /// <summary>
    /// A robot's starting position; the tile under it is a path.
    /// </summary>
    public const char Robot = '@';

    /// <summary>
    /// A shielded shelter; each robot must end on its own one.
    /// </summary>
    public const char Shelter = 'S';

    /// <summary>
    /// One grid per region; regions are separated by blank lines. In each, (0,0) is the top-left, X grows right and
    /// Y grows down.
    /// </summary>
    public static IReadOnlyList<Grid<char>> Parse(string input)
    {
        return input
            .ReplaceLineEndings("\n")
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(ParseRegion)
            .ToList();
    }

    private static Grid<char> ParseRegion(string region)
    {
        return new Grid<char>(region
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .SelectMany((line, y) => line.Select((value, x) => new GridData<char>
            {
                Position = new Position<int>(x, y),
                Value = value,
            })));
    }

    /// <summary>
    /// The fewest single-robot moves (up, down, left or right) that put every robot in the region on its own
    /// shelter. Robots only stand on paths or shelters, and never two on one tile at the same time.
    /// TODO: solve.
    /// </summary>
    public static long MinimumInstructions(Grid<char> region)
    {
        return 0;
    }

    /// <summary>
    /// The product of every region's <see cref="MinimumInstructions"/>.
    /// </summary>
    public static Puzzle10Result Part1(IReadOnlyList<Grid<char>> regions)
    {
        var instructions = regions
            .Select(MinimumInstructions)
            .ToList();

        return new Puzzle10Result
        {
            Answer = instructions.Aggregate(1L, (product, count) => product * count),
            Instructions = instructions,
        };
    }

    /// <summary>
    /// TODO: part 2 rules.
    /// </summary>
    public static Puzzle10Result Part2(IReadOnlyList<Grid<char>> regions)
    {
        return new Puzzle10Result
        {
            Answer = 0,
            Instructions = [],
        };
    }
}

/// <summary>
/// Answer for one part, plus whatever context is useful in the UI's debug view and test failure messages.
/// </summary>
public record Puzzle10Result
{
    public required long Answer { get; init; }

    /// <summary>
    /// The fewest instructions for each region, in input order.
    /// </summary>
    public required IReadOnlyList<long> Instructions { get; init; }

    public override string ToString() => JsonSerializer.Serialize(new { Answer, Instructions });
}
