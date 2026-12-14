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
    /// How long a board takes to print, in microseconds: every trace's base time from <see cref="PrintTimes"/> times
    /// its <see cref="PositionFactor"/>. Obstructions and damaged tiles add nothing.
    /// </summary>
    public static long PrintTime(Grid<char> board)
    {
        return board
            .Where(tile => PrintTimes.ContainsKey(tile.Value))
            .Sum(tile => PrintTimes[tile.Value] * PositionFactor(tile.Position));
    }

    /// <summary>
    /// 1, plus 1 per tile above this one, plus 1000 per tile to its left: <c>1 + y + 1000x</c>.
    /// </summary>
    public static long PositionFactor(Position<int> position) => 1 + position.Y + 1000L * position.X;

    /// <summary>
    /// Fill in every damaged trace whose shape can be deduced, then estimate the print time of the traces known.
    /// </summary>
    public static Puzzle9Result Part1(Grid<char> grid)
    {
        var repaired = Repair(grid);

        return new Puzzle9Result
        {
            Answer = PrintTime(repaired),
            Grid = repaired.ToString(),
        };
    }

    /// <summary>
    /// The board with each damaged trace replaced by its shape when only one shape fits; the rest stay damaged.
    /// <para>
    /// Every tile that isn't an obstruction is a trace connecting in exactly two directions (one of the six shapes),
    /// and connections must agree: a trace connects right exactly when the tile to its right connects left. Nothing
    /// connects off the board or into an obstruction. Each damaged tile starts with all six shapes as candidates; each
    /// round drops any candidate a neighbour can't agree with, until a round drops nothing.
    /// </para>
    /// </summary>
    public static Grid<char> Repair(Grid<char> board)
    {
        var start = board
            .Where(tile => tile.Value != Obstruction)
            .ToDictionary(
                tile => tile.Position,
                tile => tile.Value == Damaged
                    ? Shapes
                    : [tile.Value]);

        var settled = Narrowings(start).Last();

        return new Grid<char>(board.Select(tile => new GridData<char>
        {
            Position = tile.Position,
            Value = settled.TryGetValue(tile.Position, out var candidates) && candidates.Count == 1
                ? candidates[0]
                : tile.Value,
        }));
    }

    /// <summary>
    /// The six trace shapes.
    /// </summary>
    private static readonly IReadOnlyList<char> Shapes = [.. Connections.Keys];

    private static readonly IReadOnlyList<Position<int>> Directions = [Up, Down, Left, Right];

    /// <summary>
    /// The candidates after each round, until a round removes nothing. Throws if a tile runs out of shapes.
    /// </summary>
    private static IEnumerable<IReadOnlyDictionary<Position<int>, IReadOnlyList<char>>> Narrowings(
        IReadOnlyDictionary<Position<int>, IReadOnlyList<char>> candidates)
    {
        var current = candidates;
        var remaining = int.MaxValue;
        while (current.Values.Sum(shapes => shapes.Count) < remaining)
        {
            yield return current;
            remaining = current.Values.Sum(shapes => shapes.Count);
            var previous = current;
            current = previous.ToDictionary(
                tile => tile.Key,
                tile => (IReadOnlyList<char>)[.. tile.Value.Where(shape => Fits(tile.Key, shape, previous))]);

            if (current.Values.Any(shapes => shapes.Count == 0))
            {
                throw new InvalidOperationException("No shape fits at least one tile: the board contradicts itself.");
            }
        }
    }

    /// <summary>
    /// Whether <paramref name="shape"/> at <paramref name="position"/> can agree with all four neighbours: each
    /// neighbour must have a candidate that connects back exactly when this shape connects to it. Off the board or
    /// into an obstruction, nothing can connect.
    /// </summary>
    private static bool Fits(
        Position<int> position,
        char shape,
        IReadOnlyDictionary<Position<int>, IReadOnlyList<char>> candidates)
    {
        return Directions.All(direction =>
        {
            var connects = Connects(shape, direction);
            var back = new Position<int>(-direction.X, -direction.Y);
            return candidates.TryGetValue(position + direction, out var neighbour)
                ? neighbour.Any(other => Connects(other, back) == connects)
                : connects == false;
        });
    }

    private static bool Connects(char shape, Position<int> direction) => Connections[shape].Contains(direction);

    /// <summary>
    /// Fill in every damaged trace so all the traces form a single circuit, then add up the whole board's print time.
    /// </summary>
    public static Puzzle9Result Part2(Grid<char> grid)
    {
        var solved = Puzzle9Circuit.Solve(grid)
            ?? throw new InvalidOperationException("No single circuit fits this board.");

        return new Puzzle9Result
        {
            Answer = PrintTime(solved),
            Grid = solved.ToString(),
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
