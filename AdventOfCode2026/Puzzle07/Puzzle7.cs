namespace AdventOfCode2026.Puzzle7;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.Json;

public static class Puzzle7er
{
    /// <summary>
    /// One <see cref="Clue"/> per non-empty line.
    /// </summary>
    public static IReadOnlyList<Clue> Parse(string input)
    {
        return input
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(Clue.Parse)
            .ToList();
    }

    /// <summary>
    /// TODO: part 1 rules.
    /// </summary>
    public static Puzzle7Result Part1(IReadOnlyList<Clue> clues)
    {
        var clueByKey = clues
        .GroupBy(clue => clue.Name)
            .ToDictionary(grp => grp.Key, grp => (IReadOnlyCollection<Clue>)[.. grp]);

        var shovelPos = ResolvePosition("SHOVEL", clueByKey);

        return new Puzzle7Result
        {
            Answer = shovelPos ?? throw new ArgumentNullException("no answer found"),
            Clues = clues
        };
    }

    private static Position<long>? ResolvePosition(string target, Dictionary<string, IReadOnlyCollection<Clue>> clueByKey)
    {
        if (clueByKey.TryGetValue(target, out var targetClues))
        {
            foreach (var targetClue in targetClues)
            {
                switch (targetClue)
                {
                    case AtClue atClue:
                        return atClue.Position;
                    case OffsetClue offsetClue:
                        var fromPos = ResolvePosition(offsetClue.From, clueByKey);
                        if (fromPos is not null)
                        {
                            return new Position<long>(
                                fromPos.Value.X + offsetClue.Offset.X,
                                fromPos.Value.Y + offsetClue.Offset.Y,
                                fromPos.Value.Z + offsetClue.Offset.Z
                            );
                        }
                        break;
                    case BetweenClue betweenClue:
                        var firstPos = ResolvePosition(betweenClue.First, clueByKey);
                        var secondPos = ResolvePosition(betweenClue.Second, clueByKey);
                        if (firstPos is not null && secondPos is not null)
                            return new Position<long>(
                                (firstPos.Value.X + secondPos.Value.X) / 2,
                                (firstPos.Value.Y + secondPos.Value.Y) / 2,
                                (firstPos.Value.Z + secondPos.Value.Z) / 2
                            );
                        break;
                    default:
                        throw new InvalidOperationException($"Unknown clue type: {targetClue.GetType().Name}");
                }
            }
        }

        return null;
    }

    /// <summary>
    /// TODO: part 2 rules.
    /// </summary>
    public static Puzzle7Result Part2(IReadOnlyList<Clue> clues) => throw new NotImplementedException();
}

/// <summary>
/// One line of the input: where the named thing is, either outright or relative to other named things.
/// </summary>
public abstract record Clue
{
    /// <summary>
    /// The thing this clue places, e.g. `A` or `SHOVEL`.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Parse one of
    /// <list type="bullet">
    /// <item>`A is at 10606,13707`</item>
    /// <item>`B is +17,-161 from A`</item>
    /// <item>`D is between E and B`</item>
    /// </list>
    /// </summary>
    public static Clue Parse(string line)
    {
        return line.Split(' ') switch
        {
        [var name, "is", "at", var position] => new AtClue { Name = name, Position = Position<long>.Parse(position) },
        [var name, "is", var offset, "from", var from] => new OffsetClue { Name = name, Offset = Position<long>.Parse(offset), From = from },
        [var name, "is", "between", var first, "and", var second] => new BetweenClue { Name = name, First = first, Second = second },
            _ => throw new FormatException($"Unrecognised clue: {line}"),
        };
    }

}

/// <summary>
/// `A is at 10606,13707`.
/// </summary>
public record AtClue : Clue
{
    public required Position<long> Position { get; init; }
}

/// <summary>
/// `B is +17,-161 from A`: B = A + offset.
/// </summary>
public record OffsetClue : Clue
{
    public required Position<long> Offset { get; init; }

    public required string From { get; init; }
}

/// <summary>
/// `D is between E and B`.
/// </summary>
public record BetweenClue : Clue
{
    public required string First { get; init; }

    public required string Second { get; init; }
}

/// <summary>
/// Answer for one part, plus whatever context is useful in the UI's debug view and test failure messages.
/// </summary>
public record Puzzle7Result
{
    /// <summary>
    /// The puzzle answer.
    /// </summary>
    public required Position<long> Answer { get; init; }

    /// <summary>
    /// The clues that were solved.
    /// </summary>
    public required IReadOnlyList<Clue> Clues { get; init; }

    public override string ToString() => JsonSerializer.Serialize(this);
}
