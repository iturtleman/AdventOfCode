namespace AdventOfCode2026.Puzzle11;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

public static partial class Puzzle11er
{
    /// <summary>
    /// The item number of the official North Pole hard copy of pi.
    /// </summary>
    public const long PiItemNumber = 2026;

    /// <summary>
    /// One instruction per line, in program order: <c>acc = acc + N</c> or <c>acc = N - acc</c>, optionally followed
    /// by <c>if acc &lt; N</c> or <c>if acc &gt; N</c>. Any <c>N</c> may be negative.
    /// </summary>
    public static IReadOnlyList<Puzzle11Instruction> Parse(string input)
    {
        return [.. input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(ParseInstruction)];
    }

    private static Puzzle11Instruction ParseInstruction(string line)
    {
        var match = InstructionPattern.Match(line);
        if (match.Success)
        {
            return new Puzzle11Instruction
            {
                Operation = match.Groups["add"].Success
                    ? Puzzle11Operation.Add
                    : Puzzle11Operation.SubtractFrom,
                Operand = match.Groups["add"].Success
                    ? ParseNumber(match.Groups["add"])
                    : ParseNumber(match.Groups["subtract"]),
                Condition = match.Groups["limit"].Success
                    ? new Puzzle11Condition
                    {
                        Comparison = match.Groups["comparison"].Value == "<"
                            ? Puzzle11Comparison.LessThan
                            : Puzzle11Comparison.GreaterThan,
                        Limit = ParseNumber(match.Groups["limit"]),
                    }
                    : null,
            };
        }

        throw new FormatException($"Not an instruction: '{line}'.");
    }

    private static long ParseNumber(Group group) => long.Parse(group.Value, CultureInfo.InvariantCulture);

    private static Regex InstructionPattern = new(@"^acc = (acc \+ (?<add>-?\d+)|(?<subtract>-?\d+) - acc)( if acc (?<comparison>[<>]) (?<limit>-?\d+))?$", RegexOptions.Compiled, TimeSpan.FromSeconds(1));

    /// <summary>
    /// The location ID the program reports for item <see cref="PiItemNumber"/>.
    /// </summary>
    public static Puzzle11Result Part1(IReadOnlyList<Puzzle11Instruction> program)
    {
        var accumulators = Run(program, PiItemNumber);

        return new Puzzle11Result
        {
            Answer = accumulators[^1],
            Accumulators = accumulators,
        };
    }

    /// <summary>
    /// The accumulator after each instruction, starting subtract <paramref name="itemNumber"/>. The last is the location ID.
    /// </summary>
    private static IReadOnlyList<long> Run(IReadOnlyList<Puzzle11Instruction> program, long itemNumber)
    {
        return program
            .Aggregate(
                new List<long>(program.Count),
                (accumulators, instruction) =>
                [
                    .. accumulators,
                    Execute(instruction, accumulators.Count == 0
                        ? itemNumber
                        : accumulators[^1]),
                ]);
    }

    /// <summary>
    /// The accumulator after <paramref name="instruction"/>; unchanged when its condition isn't met.
    /// </summary>
    public static long Execute(Puzzle11Instruction instruction, long accumulator)
    {
        return IsMet(instruction.Condition, accumulator)
            ? instruction.Operation switch
            {
                Puzzle11Operation.Add => accumulator + instruction.Operand,
                Puzzle11Operation.SubtractFrom => instruction.Operand - accumulator,
                _ => throw new ArgumentOutOfRangeException(nameof(instruction), instruction.Operation, null),
            }
            : accumulator;
    }

    /// <summary>
    /// Whether an instruction with <paramref name="condition"/> runs. One without a condition always does.
    /// </summary>
    internal static bool IsMet(Puzzle11Condition? condition, long accumulator)
    {
        return condition switch
        {
            null => true,
            { Comparison: Puzzle11Comparison.LessThan } => accumulator < condition.Limit,
            { Comparison: Puzzle11Comparison.GreaterThan } => accumulator > condition.Limit,
            _ => throw new ArgumentOutOfRangeException(nameof(condition), condition.Comparison, null),
        };
    }

    /// <summary>
    /// How many location IDs the program turns into item <see cref="PiItemNumber"/>.
    /// </summary>
    public static Puzzle11Result Part2(IReadOnlyList<Puzzle11Instruction> program)
    {
        var spans = RunAllLocations(program, PiItemNumber);

        return new Puzzle11Result
        {
            Answer = CountLocations(spans, PiItemNumber),
            Accumulators = [],
            Spans = spans,
        };
    }

    /// <summary>
    /// How many of the location IDs behind <paramref name="spans"/> ended on <paramref name="accumulator"/>.
    /// </summary>
    public static long CountLocations(IReadOnlyList<Puzzle11Span> spans, long accumulator)
    {
        return spans
            .Where(span => span.From <= accumulator && accumulator <= span.To)
            .Sum(span => span.Locations);
    }

    /// <summary>
    /// Runs every location ID that could end on <paramref name="itemNumber"/> at once, and returns how many end on each
    /// accumulator value.
    /// <para>
    /// An instruction brings the accumulator at most its operand's size closer to 0, so a location ID further from 0
    /// than <paramref name="itemNumber"/> plus all the operands' sizes can't end on it. An instruction only cuts at its
    /// limit and shifts or flips the part it applies to, so the number of spans grows by a few per instruction, however
    /// many location IDs there are.
    /// </para>
    /// </summary>
    public static IReadOnlyList<Puzzle11Span> RunAllLocations(IReadOnlyList<Puzzle11Instruction> program, long itemNumber)
    {
        return program
            .Aggregate(EveryLocation(program, itemNumber), (spans, instruction) => Execute(instruction, spans));
    }

    /// <summary>
    /// The spans before the program runs: every location ID that could end on <paramref name="itemNumber"/>, once each.
    /// </summary>
    internal static IReadOnlyList<Puzzle11Span> EveryLocation(IReadOnlyList<Puzzle11Instruction> program, long itemNumber)
    {
        // it can only be the target + largest operand in input away from 0
        var furthest = Math.Abs(itemNumber) + program
            .Sum(instruction => Math.Abs(instruction.Operand));

        // run on the now limited range rather than +-INF (could be near in worst case but w/e, it's less)
        return
        [
            new Puzzle11Span
            {
                From = -furthest,
                To = furthest,
                Locations = 1,
            },
        ];
    }

    /// <summary>
    /// All the <paramref name="spans"/> after <paramref name="instruction"/>, without overlaps.
    /// </summary>
    internal static IReadOnlyList<Puzzle11Span> Execute(Puzzle11Instruction instruction, IReadOnlyList<Puzzle11Span> spans)
    {
        return Combine(spans
            .SelectMany(span => Execute(instruction, span)));
    }

    /// <summary>
    /// <paramref name="span"/> after <paramref name="instruction"/>: the part that meets the condition, changed, and the
    /// part that doesn't, as it was.
    /// </summary>
    internal static IEnumerable<Puzzle11Span> Execute(Puzzle11Instruction instruction, Puzzle11Span span)
    {
        var (met, unmet) = Split(instruction.Condition, span);
        var always = instruction with { Condition = null };
        var ends = new[] { Execute(always, met.From), Execute(always, met.To) };
        var changed = met with
        {
            From = ends.Min(),
            To = ends.Max(),
        };

        return new[]
            {
                (Before: met, After: changed),
                (Before: unmet, After: unmet)
            }
            .Where(part => part.Before.From <= part.Before.To)
            .Select(part => part.After);
    }

    /// <summary>
    /// The parts of <paramref name="span"/> that do and don't meet <paramref name="condition"/>. An empty part has
    /// <see cref="Puzzle11Span.From"/> after <see cref="Puzzle11Span.To"/>.
    /// </summary>
    internal static (Puzzle11Span Met, Puzzle11Span Unmet) Split(Puzzle11Condition? condition, Puzzle11Span span)
    {
        return condition switch
        {
            null => (span, span with { From = span.To + 1 }),
            { Comparison: Puzzle11Comparison.LessThan } => (
                // convert to inclusive since instructions are < but we do <= in our edge
                span with { To = Math.Min(span.To, condition.Limit - 1) },
                span with { From = Math.Max(span.From, condition.Limit) }),
            { Comparison: Puzzle11Comparison.GreaterThan } => (
                // convert to inclusive since instructions are > but we do >= in our edge
                span with { From = Math.Max(span.From, condition.Limit + 1) },
                span with { To = Math.Min(span.To, condition.Limit) }),
            _ => throw new ArgumentOutOfRangeException(nameof(condition), condition.Comparison, null),
        };
    }

    /// <summary>
    /// The same counts as <paramref name="spans"/>, without overlaps: where spans overlap, their locations are added.
    /// </summary>
    private static IReadOnlyList<Puzzle11Span> Combine(IEnumerable<Puzzle11Span> spans)
    {
        // How much the count changes at each accumulator value, going up.
        // this skips anything that doesn't change the value
        var changes = spans
            .SelectMany(span => new[]
            {
                // the value of the span
                (At: span.From, Change: span.Locations),
                // the area that is removed from valid answers
                (At: span.To + 1, Change: -span.Locations),
            })
            // match on start range to calculate the specific final number for overlapping ranges
            .GroupBy(change => change.At, change => change.Change)
            // apply total effect of the change
            .Select(group => (At: group.Key, Change: group.Sum()))
            // only keep the ones that do not cancel out at 0 to remove dupes / things filtered by operands
            .Where(change => change.Change != 0)
            // order by the start range to make an edge list
            .OrderBy(change => change.At)
            .ToList();

        var combined = new List<Puzzle11Span>(changes.Count);
        var locations = 0L;

        // count actual changes and emit ranges rather than keeping track of each number since each number is an insane amount of memory
        foreach (var (current, next) in changes.Zip(changes.Skip(1)))
        {
            locations += current.Change;

            // skip negative range since you can't have anti-locations
            if (locations > 0)
            {
                combined.Add(new Puzzle11Span
                {
                    // current range
                    From = current.At,
                    // remove the edge that is in the next applied rule
                    To = next.At - 1,
                    // the actual final location count within the range
                    Locations = locations,
                });
            }
        }

        return combined;
    }
}

/// <summary>
/// A run of accumulator values that the same number of location IDs lead to.
/// </summary>
public sealed record Puzzle11Span
{
    /// <summary>
    /// start of the span (inclusive)
    /// </summary>
    public required long From { get; init; }

    /// <summary>
    /// The last value in the span (inclusive).
    /// </summary>
    public required long To { get; init; }

    /// <summary>
    /// How many location IDs lead to each value in the span.
    /// </summary>
    public required long Locations { get; init; }
}

public enum Puzzle11Operation
{
    /// <summary>
    /// <c>acc = acc + operand</c>
    /// </summary>
    Add,

    /// <summary>
    /// <c>acc = operand - acc</c>
    /// </summary>
    SubtractFrom,
}

public enum Puzzle11Comparison
{
    LessThan,
    GreaterThan,
}

/// <summary>
/// One line of the program: a change to the accumulator, and when it applies.
/// </summary>
public sealed record Puzzle11Instruction
{
    public required Puzzle11Operation Operation { get; init; }

    public required long Operand { get; init; }

    /// <summary>
    /// The <c>if</c> on the line; null when it has none.
    /// </summary>
    public required Puzzle11Condition? Condition { get; init; }
}

/// <summary>
/// The <c>if acc &lt; limit</c> or <c>if acc &gt; limit</c> part of an instruction.
/// </summary>
public sealed record Puzzle11Condition
{
    public required Puzzle11Comparison Comparison { get; init; }

    public required long Limit { get; init; }
}

/// <summary>
/// Answer for one part, plus whatever context is useful in the UI's debug view and test failure messages.
/// </summary>
public record Puzzle11Result
{
    public required long Answer { get; init; }

    /// <summary>
    /// The accumulator after each instruction, in program order. Empty for part 2.
    /// </summary>
    public required IReadOnlyList<long> Accumulators { get; init; }

    /// <summary>
    /// Part 2's final accumulator values and how many location IDs lead to each. Empty for part 1.
    /// </summary>
    public IReadOnlyList<Puzzle11Span> Spans { get; init; } = [];

    public override string ToString() => JsonSerializer.Serialize(new { Answer, Accumulators, Spans });
}
