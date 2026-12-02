
using System.Linq;

namespace AdventOfCode2024;

public class SafeLevelChecker
{
    public static IReadOnlyCollection<int> ParseLinePart1(string line)
    {
        var splityy = line.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(int.Parse);
        return splityy.ToList();
    }

    public static bool WigglesCorrectlyTolerant(IReadOnlyCollection<int> locations1, int allowedFailures)
    {
        var isValidAlready = WigglesCorrectly(locations1);
        if (isValidAlready)
            return isValidAlready;
        var chonks = Enumerable.Range(0, locations1.Count()).Select(a => GetSkippingI(locations1, a));
        return chonks.Any(WigglesCorrectly);
    }

    private static IEnumerable<int> GetSkippingI(IReadOnlyCollection<int> item, int indexToSkip)
    {
        var i = 0;
        foreach (var val in item)
        {
            if (i++ == indexToSkip)
                continue;
            yield return val;
        }
    }

    public static bool WigglesCorrectly(IEnumerable<int> locations1)
    {
        var current = locations1.First();
        var up = locations1.Skip(1).First() > current;
        foreach (var location in locations1.Skip(1))
        {
            if (Math.Abs(current - location) > 3)
                return false;
            if ((!up && current > location)
                || (up && current < location))
            {
                current = location;
            }
            else
                return false;
        }
        return true;
    }

    public static int SafeCount(IEnumerable<bool> locations)
    {
        return locations.Where(a => a).Count();
    }
}
