namespace AdventOfCode2026.Puzzle4;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public static class Puzzle04er
{
    /// <summary>
    /// One program per line: waypoint color letters (roygbv) with '?' wildcards.
    /// </summary>
    public static IReadOnlyList<string> Parse(string input)
    {
        return input
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim())
            .ToList();
    }

    /// <summary>
    /// The color code set an instruction can be.
    /// </summary>
    public const string Colors = "roygbv";

    /// <summary>
    /// Color used for a free instruction when the barcode has no usable color of its own (e.g. "???").
    /// </summary>
    public static char DefaultColor = Colors[0];

    /// <summary>
    /// The shortest instructions that, repeated, produce <paramref name="barcode"/>, where each '?' in the
    /// barcode can be any color in <see cref="Colors"/>.
    /// Every length is tried from 1 up; the barcode's own length always works.
    /// </summary>
    public static string GetMinimalInstructionsToProduceBarcode(string barcode)
    {
        return Enumerable.Range(1, barcode.Length)
            .Select(length => InstructionsOfLength(barcode, length))
            .First(instructions => instructions is not null)!;
    }

    /// <summary>
    /// Instruction <c>slot</c> produces barcode positions <c>slot</c>, <c>slot + length</c>, … so all the known
    /// colors at those positions must agree. Returns null when any slot sees two different colors.
    /// </summary>
    private static string? InstructionsOfLength(string barcode, int length)
    {
        // One pass over the barcode per length (part 2's barcode is one very long line).
        var knownColorsBySlot = barcode
            // For each color in the barcode, note its position modulo the instruction length this makes .First above get the shortest possible instructions
            .Select((color, position) => (Color: color, Slot: position % length))
            .Where(known => IsColor(known.Color))
            .Distinct()
            .ToLookup(known => known.Slot, known => known.Color);

        // get the possible colors for a given slot
        var possibleColorsPerSlot = Enumerable.Range(0, length)
            .Select(slot => knownColorsBySlot[slot].ToList())
            .ToList();

        // When no instruction set is asked to be two differen colors, we can fill the slots
        return possibleColorsPerSlot.All(known => known.Count <= 1)
            ? FillInstructions(possibleColorsPerSlot, barcode.Where(IsColor).Distinct().ToList())
            : null;
    }

    /// <summary>
    /// A slot with a known color keeps it. A free slot (only ever '?') takes the first color already present in
    /// the barcode that differs from the instruction before it, falling back to <see cref="DefaultColor"/>.
    /// </summary>
    /// <param name="knownColorsBySlot">for each instruction, its known color (one) or none</param>
    /// <param name="presentColors">colors in the barcode, in order of first appearance</param>
    private static string FillInstructions(IReadOnlyList<List<char>> knownColorsBySlot, IReadOnlyList<char> presentColors)
    {
        return knownColorsBySlot.Aggregate(
            string.Empty,
            (instructions, known) =>
            {
                var toAppend = known.Count == 1
                    ? known[0]
                    : presentColors.Except(instructions.TakeLast(1)).FirstOrDefault(DefaultColor);
                return $"{instructions}{toAppend}";
            });
    }

    private static bool IsColor(char c) => Colors.Contains(c);

    /// <summary>
    /// TODO: part 1 rules.
    /// </summary>
    public static Puzzle04Result Part1(IReadOnlyList<string> programs)
    {
        var shortest = programs.Select(GetMinimalInstructionsToProduceBarcode).ToList();
        return new Puzzle04Result
        {
            Instructions = shortest,
            Programs = programs,
        };
    }

    /// <summary>
    /// The lines are really one very long barcode: join them and find its minimal instructions.
    /// </summary>
    public static Puzzle04Result Part2(IReadOnlyList<string> programs)
    {
        var barcode = string.Concat(programs);
        return new Puzzle04Result
        {
            Instructions = [GetMinimalInstructionsToProduceBarcode(barcode)],
            Programs = [barcode],
        };
    }
}

/// <summary>
/// Answer for one part, plus whatever context is useful in the UI's debug view and test failure messages.
/// </summary>
public record Puzzle04Result
{
    /// <summary>
    /// Minimal instructions for each program (line).
    /// </summary>
    public required IReadOnlyList<string> Instructions { get; init; }

    /// <summary>
    /// The programs (barcodes) that were run.
    /// </summary>
    public required IReadOnlyList<string> Programs { get; init; }

    /// <summary>
    /// The puzzle answer: total length of all the minimal instructions.
    /// </summary>
    public int Answer => Instructions.Sum(i => i.Length);

    public override string ToString() => JsonSerializer.Serialize(this);
}
