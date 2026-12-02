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
            var totalRot = instruction.Quantity * (instruction.Direction.Equals(DialDirection.L) ? -1 : 1);
            var timesCrossed0 = Math.Abs(totalRot) / m;

            var afterRot = (current + totalRot) % m;
            if (afterRot <= 0 && current != 0
             || afterRot > MaxValue)
                timesCrossed0++;
            afterRot = (afterRot + m) % m;

            current = afterRot;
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