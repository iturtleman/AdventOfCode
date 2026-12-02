namespace AdventOfCode2025.Helpers;

public class MapDistanceChecker
{
    public static (int left, int right) ParseLinePart1(string line)
    {
        var splityy = line.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return (int.Parse(splityy[0]), int.Parse(splityy[1]));
    }

    public static int GetDistance(IEnumerable<int> locations1, IEnumerable<int> locations2)
    {
        var l1Ordered = locations1.OrderBy(a => a);
        var l2Ordered = locations2.OrderBy(a => a);
        return l1Ordered.Zip(l2Ordered, (i, j) => Math.Abs(j - i)).Sum();
    }

    public static int SimilarityScore(List<int> lefty, List<int> righty)
    {
        var l1Ordered = lefty.OrderBy(a => a);
        var l2Ordered = righty.OrderBy(a => a).GroupBy(a => a).ToDictionary(a => a.Key, a => a.Count());
        var scorePerVal = SimilarityScorePerValue(l1Ordered, l2Ordered);
        return scorePerVal.Sum(kvp => kvp.lefty * kvp.numRight);
    }

    private static IEnumerable<(int lefty, int numRight)> SimilarityScorePerValue(IOrderedEnumerable<int> l1Ordered, Dictionary<int, int> l2Ordered)
    {
        return l1Ordered.Select(a => (a, l2Ordered.TryGetValue(a, out var val) ? val : 0));
    }
}
