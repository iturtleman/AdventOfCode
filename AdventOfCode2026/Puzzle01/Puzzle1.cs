namespace AdventOfCode2026.Puzzle1;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

/// <summary>
/// Result of grouping the input numbers by how often they occur.
/// </summary>
/// <param name="Groups">number → occurrence count, in ranked order</param>
/// <param name="Top">the first three numbers in ranked order</param>
/// <param name="Product">product of <paramref name="Top"/></param>
public record SupplyRailwayResult(IReadOnlyDictionary<int, int> Groups, int[] Top, int Product)
{
    public override string ToString() => JsonSerializer.Serialize(new { Product, Top, Groups });
}

public static class SupplyRailway
{
    public const int TopCount = 3;

    public static IReadOnlyList<int> Parse(string input) =>
        input.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToList();

    /// <summary>
    /// Most frequent numbers first; ties go to the larger number.
    /// </summary>
    public static SupplyRailwayResult Part1(IEnumerable<int> numbers) =>
        Rank(numbers.GroupBy(a => a).OrderByDescending(a => a.Count()));

    /// <summary>
    /// Least frequent numbers first; ties go to the larger number.
    /// </summary>
    public static SupplyRailwayResult Part2(IEnumerable<int> numbers) =>
        Rank(numbers.GroupBy(a => a).OrderBy(a => a.Count()));

    private static SupplyRailwayResult Rank(IOrderedEnumerable<IGrouping<int, int>> byCount)
    {
        var groups = byCount
            .ThenByDescending(a => a.Key)
            .ToDictionary(grp => grp.Key, grp => grp.Count());

        var top = groups.Keys.Take(TopCount).ToArray();
        return new SupplyRailwayResult(groups, top, top.Aggregate((a, b) => a * b));
    }
}
