
using System.IO;
using System.Linq;
using AdventOfCode2025.Helpers;

namespace AdventOfCode2025;

public class IdRangeCheckerChecker
{
    public static Range<long> ParseLinePart1(string line)
    {
        var splityy = line.Split(['-'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(long.Parse);
        return new Range<long>(splityy.First(), splityy.Last());
    }

    public static IEnumerable<long> GetInvalidIds(Range<long> range, Predicate<long> checkToRun)
    {
        var ids = range
            .AsParallel()
            .WithDegreeOfParallelism(Environment.ProcessorCount)
            .Where(shiftedId => checkToRun(shiftedId));
        return ids;
    }

    public static bool IdIsInvalid(long testId, int numParts = 2)
    {
        var idStr = testId.ToString();
        if (idStr.Length % numParts != 0)
        {
            return false;
        }

        var chunkSize = (int)Math.Ceiling(idStr.Length / (float)numParts);
        var chunks = idStr
            .Chunk(chunkSize)
            .Select(a => long.Parse(a))
            .ToHashSet();
        var isInvalid = chunks.Count == 1 && idStr.Length > 1;
        return isInvalid;
    }

    public static bool Part2(long l)
    {
        return Enumerable.Range(2, (l.ToString().Length) - 1)
            .Any(parts => IdRangeCheckerChecker.IdIsInvalid(l, parts));
    }
}