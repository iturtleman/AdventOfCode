
using System.Linq;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

namespace AdventOfCode2024;

public class CorruptedMultiplierFixer
{
    /// <summary>
    /// https://www.nodexr.net/?parse=mul%5C((%3F%3CLeft%3E%5Cd%7B1,3%7D),(%3F%3CRight%3E%5Cd%7B1,3%7D)%5C)&search=xmul(2,4)%0A%25%26mul%5B3,7%5D%0A!@%5Edo_not_mul(5,5)%0A%2Bmul(32,64%5D%0Athen(%0Amul(11,8)%0Amul(8,5)%0A)
    /// </summary>
    public static Regex multReg = new Regex(@"mul\((?<Left>\d{1,3}),(?<Right>\d{1,3})\)", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public static Regex doReg = new Regex(@"do\(\)", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    public static Regex doNotReg = new Regex(@"don't\(\)", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    public static IEnumerable<MultiplyInstruction> ParseLinePart1(string line)
    {
        return multReg.Matches(line).Select(match => new MultiplyInstruction(
            int.Parse(match.Groups["Left"].Value),
            int.Parse(match.Groups["Right"].Value)
            )).ToList();
    }

    public static IEnumerable<MultiplyInstruction> ParseLinePart2(string line)
    {
        var matches = multReg.Matches(line).Select(match => new
        {
            match,
            Instruction = new MultiplyInstruction(
              int.Parse(match.Groups["Left"].Value),
              int.Parse(match.Groups["Right"].Value)
            )
        }).ToList();
        var doNotRes = doNotReg.Matches(line).Select(a => a.Index).ToList();
        var doRes = doReg.Matches(line).Select(a => a.Index).ToList();
        int lastIndex = line.Length - 1;
        var current = (start: 0, end: lastIndex);
        var doIndex = 0;
        var matchIndex = 0;
        foreach (var doNot in doNotRes)
        {
            while (matchIndex < matches.Count && matches[matchIndex].match.Index < doNot)
            {
                yield return matches[matchIndex++].Instruction;
            }

            var start = (current.start, doNot, true);

            while (doIndex < doRes.Count && doRes[doIndex] < doNot)
            {
                doIndex++;
            }
            var rest = (start: doNot, end: doIndex >= doRes.Count ? lastIndex : (doRes[doIndex] - 1), false);
            current = (rest.end + 1, lastIndex);

            while (matchIndex < matches.Count
                && matches[matchIndex].match.Index < rest.end)
                matchIndex++;
        }

        while (matchIndex < matches.Count)
        {
            yield return matches[matchIndex++].Instruction;
        }
    }

    public record MultiplyInstruction(int Left, int Right)
    {
        public int Multiplied => Left * Right;
    }
}
