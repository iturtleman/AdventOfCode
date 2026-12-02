namespace AdventOfCode2025.Puzzle1;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


public static class ZeroSafeCounter
{
    /// <summary>
    /// https://www.nodexr.net/?parse=(%3F%3CDirection%3E%5Cw)(%3F%3CQuantity%3E%5Cd%2B)&search=L68%0AL30%0AR48%0AL5%0AR60%0AL55%0AL1%0AL99%0AR14%0AL82&replace=%27$1%27%20%27$2%22
    /// </summary>
    public static Regex RotationRegex = new(@"(?<Direction>\w)(?<Quantity>\d+)", RegexOptions.Compiled | RegexOptions.ExplicitCapture, TimeSpan.FromSeconds(1));
    public static SafeDialInstruction ParseLinePart1(string line)
    {
        var match = RotationRegex.Match(line);
        return new SafeDialInstruction
        {
            Direction = match.Groups["Direction"].Value.Equals("L") ? DialDirection.L : DialDirection.R,
            Quantity = int.Parse(match.Groups["Quantity"].Value),
        };
    }
    public static IEnumerable<ZeroSafeCounterStep> GetNumberOfZeroes(int startPosition, IReadOnlyCollection<SafeDialInstruction> instructions, int MaxValue = 99)
    {
        var current = startPosition;
        var numZeroes = 0;
        var numZeroes2 = 0;
        var m = MaxValue + 1;
        yield return new() { NumberOfZeroes = numZeroes, NumberOfZeroesPart2 = numZeroes2, CurrentPosition = current, };

        foreach (var instruction in instructions)
        {
            var quantity = instruction.Quantity;
            var isLeft = instruction.Direction.Equals(DialDirection.L);

            // How many of this rotation's clicks k = 1..quantity leave the dial on 0, including the last click.
            // The dial has m positions (0..MaxValue) and current is always in 0..m-1 here.
            // All values are non-negative, so integer division rounds down.
            var timesCrossed0 = isLeft
                // Left: after k clicks the dial shows current - k (wrapped),
                // so it is on 0 when k = current, current + m, current + 2m, ...
                ? current == 0
                    // Already on 0: the k = current = 0 "hit" is the starting position, not a click
                    // (the previous rotation counted it). The dial is back on 0 only after
                    // each full lap: k = m, 2m, ...  e.g. 0 L5 → 0, 0 L100 → 1.
                    ? quantity / m
                    : quantity >= current
                        // First hit at k = current, then one more every m clicks of what's left.
                        // e.g. 50 L68 → 1 + 18/100 = 1, 55 L55 → 1 (finishes on 0), 50 L250 → 1 + 2 = 3.
                        ? 1 + (quantity - current) / m
                        // Stops before reaching 0. e.g. 82 L30 → 0.
                        : 0
                // Right: after k clicks the dial shows current + k (unwrapped), so it is on 0 whenever
                // that is a multiple of m. Count the multiples of m in current+1 .. current+quantity;
                // since current < m that is just (current + quantity) / m. Starting on 0 needs no special
                // case because the range starts at current + 1.
                // e.g. 95 R60 → 155/100 = 1 (passes 0), 52 R48 → 1 (finishes on 0), 0 R14 → 0, 30 R250 → 2.
                : (current + quantity) / m;

            // Where the dial ends up. Crossings are counted above, before this wrap discards how far the dial went.
            current = MathExtensions.Mod(((current + (isLeft ? -quantity : quantity))), m);
            if (current == 0)
            {
                numZeroes++;
            }
            numZeroes2 += timesCrossed0;
            yield return new ZeroSafeCounterStep
            {
                NumberOfZeroes = numZeroes,
                NumberOfZeroesPart2 = numZeroes2,
                CurrentPosition = current,
                CurrInstruction = instruction,
            };
        }
    }
}

public record SafeDialInstruction
{
    public required DialDirection Direction { get; init; }
    public required int Quantity { get; init; }
}
public enum DialDirection
{
    None,
    L,
    R,
}
public record ZeroSafeCounterStep
{
    public required int NumberOfZeroes { get; init; }
    public required int NumberOfZeroesPart2 { get; init; }
    public required int CurrentPosition { get; init; }
    public SafeDialInstruction? CurrInstruction { get; init; }

}