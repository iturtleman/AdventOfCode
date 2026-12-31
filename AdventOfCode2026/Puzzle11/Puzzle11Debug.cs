namespace AdventOfCode2026.Puzzle11;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Frames for the UI's debug view, one per instruction. They run the program with the same functions that
/// <see cref="Puzzle11er.Part1"/> and <see cref="Puzzle11er.Part2"/> use.
/// </summary>
public static class Puzzle11Debug
{
    /// <summary>
    /// Part 1 frames: what each instruction does to the accumulator.
    /// </summary>
    public static IEnumerable<Puzzle11AccumulatorFrame> Part1Frames(IReadOnlyList<Puzzle11Instruction> program)
    {
        var accumulators = Puzzle11er.Part1(program).Accumulators;
        var steps = program
            .Zip(accumulators.Prepend(Puzzle11er.PiItemNumber), accumulators)
            .Select((step, index) => new Puzzle11AccumulatorStep
            {
                Number = index + 1,
                Instruction = step.First,
                Before = step.Second,
                After = step.Third,
            })
            .ToList();

        return steps
            .Select(step => new Puzzle11AccumulatorFrame
            {
                Total = steps.Count,
                Steps = [.. steps
                    .Take(step.Number)
                    .TakeLast(Puzzle11AccumulatorFrame.StepsShown)],
            });
    }

    /// <summary>
    /// Part 2 frames: what each instruction does to the spans that hold every location ID.
    /// </summary>
    public static IEnumerable<Puzzle11SpanFrame> Part2Frames(IReadOnlyList<Puzzle11Instruction> program)
    {
        var spans = Puzzle11er.EveryLocation(program, Puzzle11er.PiItemNumber);
        foreach (var (instruction, index) in program
            .Select((instruction, index) => (instruction, index)))
        {
            var frame = SpanFrame(instruction, index + 1, program.Count, spans);
            yield return frame;
            spans = frame.After;
        }
    }

    private static Puzzle11SpanFrame SpanFrame(
        Puzzle11Instruction instruction,
        int number,
        int total,
        IReadOnlyList<Puzzle11Span> spans)
    {
        var parts = spans
            .Select(span => Puzzle11er.Split(instruction.Condition, span))
            .ToList();
        var met = NotEmpty(parts
            .Select(part => part.Met));

        return new Puzzle11SpanFrame
        {
            Number = number,
            Total = total,
            Instruction = instruction,
            Met = met,
            Unmet = NotEmpty(parts
                .Select(part => part.Unmet)),
            Changed = [.. met
                .SelectMany(span => Puzzle11er.Execute(instruction, span))],
            After = Puzzle11er.Execute(instruction, spans),
        };
    }

    private static IReadOnlyList<Puzzle11Span> NotEmpty(IEnumerable<Puzzle11Span> spans)
    {
        return [.. spans
            .Where(span => span.From <= span.To)];
    }

    /// <summary>
    /// <paramref name="instruction"/> as it's written in the program.
    /// </summary>
    internal static string Describe(Puzzle11Instruction instruction)
    {
        var change = instruction.Operation == Puzzle11Operation.Add
            ? $"acc = acc + {instruction.Operand}"
            : $"acc = {instruction.Operand} - acc";

        return instruction.Condition switch
        {
            null => change,
            { Comparison: Puzzle11Comparison.LessThan } condition => $"{change} if acc < {condition.Limit}",
            { } condition => $"{change} if acc > {condition.Limit}",
        };
    }
}

/// <summary>
/// One instruction of part 1 and what it did.
/// </summary>
public sealed record Puzzle11AccumulatorStep
{
    /// <summary>
    /// The instruction's place in the program, from 1.
    /// </summary>
    public required int Number { get; init; }

    public required Puzzle11Instruction Instruction { get; init; }

    public required long Before { get; init; }

    public required long After { get; init; }

    public override string ToString()
    {
        var result = Puzzle11er.IsMet(Instruction.Condition, Before)
            ? $"{After:N0}"
            : "skipped";

        return $"{Number,4}  {Before,23:N0}  {Puzzle11Debug.Describe(Instruction),-60}  {result,23}";
    }
}

/// <summary>
/// Part 1 just after one instruction, with the few before it.
/// </summary>
public sealed record Puzzle11AccumulatorFrame
{
    public const int StepsShown = 15;

    /// <summary>
    /// Instructions in the program.
    /// </summary>
    public required int Total { get; init; }

    /// <summary>
    /// The latest steps, oldest first.
    /// </summary>
    public required IReadOnlyList<Puzzle11AccumulatorStep> Steps { get; init; }

    public override string ToString()
    {
        return string.Join('\n', [
            $"Instruction {Steps[^1].Number} of {Total}",
            $"acc = {Steps[^1].After:N0}",
            string.Empty,
            $"{"#",4}  {"acc before",23}  {"Instruction",-60}  {"acc after",23}",
            .. Steps
                .Select(step => step.ToString()),
        ]);
    }
}

/// <summary>
/// What one instruction of part 2 did to the spans.
/// </summary>
public sealed record Puzzle11SpanFrame
{
    private const char ChangedFill = '█';
    private const char UnchangedFill = '░';
    private const char MixedFill = '▓';
    private const int ChartHeight = 8;
    private const int ChartWidth = 96;
    private const int LargestShown = 5;

    /// <summary>
    /// The instruction's place in the program, from 1.
    /// </summary>
    public required int Number { get; init; }

    /// <summary>
    /// Instructions in the program.
    /// </summary>
    public required int Total { get; init; }

    public required Puzzle11Instruction Instruction { get; init; }

    /// <summary>
    /// The parts the instruction applies to, before it runs.
    /// </summary>
    public required IReadOnlyList<Puzzle11Span> Met { get; init; }

    /// <summary>
    /// The parts the instruction leaves alone.
    /// </summary>
    public required IReadOnlyList<Puzzle11Span> Unmet { get; init; }

    /// <summary>
    /// <see cref="Met"/> after the instruction, before it's combined with <see cref="Unmet"/>.
    /// </summary>
    public required IReadOnlyList<Puzzle11Span> Changed { get; init; }

    /// <summary>
    /// Every span after the instruction.
    /// </summary>
    public required IReadOnlyList<Puzzle11Span> After { get; init; }

    /// <summary>
    /// The spans before and after as bar charts, then the spans that the most location IDs lead to.
    /// </summary>
    public override string ToString()
    {
        var before = Met
            .Select(span => (Span: span, Fill: ChangedFill))
            .Concat(Unmet
                .Select(span => (Span: span, Fill: UnchangedFill)))
            .OrderBy(bar => bar.Span.From)
            .ToList();
        var after = After
            .Select(span => (Span: span, Fill: FillAfter(span)))
            .ToList();
        var most = before
            .Concat(after)
            .Max(bar => bar.Span.Locations);
        var barWidth = Math.Clamp(ChartWidth / Math.Max(before.Count, after.Count), 1, 8);
        var ending = Number == Total
            ? $"Location IDs that end on {Puzzle11er.PiItemNumber}: {Puzzle11er.CountLocations(After, Puzzle11er.PiItemNumber):N0}"
            : string.Empty;

        return string.Join('\n', [
            $"Instruction {Number} of {Total}: {Puzzle11Debug.Describe(Instruction)}",
            ending,
            $"Before: {Extent(before)}",
            .. Chart(before, most, barWidth),
            string.Empty,
            $"After: {Extent(after)}",
            .. Chart(after, most, barWidth),
            string.Empty,
            $"{ChangedFill} changed by this instruction   {UnchangedFill} left alone   {MixedFill} both, added together",
            "One bar per span, lowest acc on the left. Taller = more location IDs per value (log scale); width isn't to scale.",
            string.Empty,
            "Most location IDs per value, after:",
            $"{"From",23}  {"To",23}  {"Location IDs",23}",
            .. After
                .OrderByDescending(span => span.Locations)
                .Take(LargestShown)
                .Select(span => $"{span.From,23:N0}  {span.To,23:N0}  {span.Locations,23:N0}"),
        ]);
    }

    private char FillAfter(Puzzle11Span span)
    {
        return Changed.Any(part => Overlaps(part, span))
            ? Unmet.Any(part => Overlaps(part, span))
                ? MixedFill
                : ChangedFill
            : UnchangedFill;
    }

    private static bool Overlaps(Puzzle11Span a, Puzzle11Span b) => a.From <= b.To && b.From <= a.To;

    private static string Extent(IReadOnlyList<(Puzzle11Span Span, char Fill)> bars)
        => $"{bars.Count} spans, acc from {bars[0].Span.From:N0} to {bars[^1].Span.To:N0}";

    /// <summary>
    /// The chart's lines, top first. <paramref name="most"/> location IDs reach the top; 1 fills only the bottom line.
    /// </summary>
    private static IEnumerable<string> Chart(
        IReadOnlyList<(Puzzle11Span Span, char Fill)> bars,
        long most,
        int barWidth)
    {
        var heights = bars
            .Select(bar => most == 1
                ? 1
                : 1 + (int)Math.Round((ChartHeight - 1) * Math.Log(bar.Span.Locations) / Math.Log(most)))
            .ToList();

        return Enumerable.Range(0, ChartHeight)
            .Select(line => string.Concat(bars
                .Zip(heights, (bar, height) => new string(
                    height >= ChartHeight - line
                        ? bar.Fill
                        : ' ',
                    barWidth))));
    }
}
