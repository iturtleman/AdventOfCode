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
                    : ParseNumber(match.Groups["from"]),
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

    private static Regex InstructionPattern = new(@"^acc = (acc \+ (?<add>-?\d+)|(?<from>-?\d+) - acc)( if acc (?<comparison>[<>]) (?<limit>-?\d+))?$", RegexOptions.Compiled, TimeSpan.FromSeconds(1));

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
    /// The accumulator after each instruction, starting from <paramref name="itemNumber"/>. The last is the location ID.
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
    private static bool IsMet(Puzzle11Condition? condition, long accumulator)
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
    /// TODO: part 2 rules.
    /// </summary>
    public static Puzzle11Result Part2(IReadOnlyList<Puzzle11Instruction> program)
    {
        return new Puzzle11Result
        {
            Answer = 0,
            Accumulators = [],
        };
    }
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
    /// The accumulator after each instruction, in program order.
    /// </summary>
    public required IReadOnlyList<long> Accumulators { get; init; }

    public override string ToString() => JsonSerializer.Serialize(new { Answer, Accumulators });
}
