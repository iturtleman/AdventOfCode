namespace AdventOfCode2025;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using AdventOfCode2025.Helpers;
using static System.Net.Mime.MediaTypeNames;

public class FreshnessChecker
{
    public IReadOnlyList<long> Ingredients { get; }

    public IReadOnlyList<Range<long>> FreshRanges { get; private set; }
    private FreshComparer RuleChecker { get; }

    public FreshnessChecker(string input)
    {
        var splitty = input.Split("\n\n");

        FreshRanges = splitty[0]
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(ToFreshnessRange)
            .ToList();

        RuleChecker = new FreshComparer(FreshRanges);

        Ingredients = splitty[1]
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(long.Parse)
            .ToList();
    }

    public Range<long> ToFreshnessRange(string line)
    {
        var splitty = line.Split('-').Select(long.Parse).ToArray();
        return new Range<long>(splitty[0], splitty[1]);
    }

    private class FreshComparer
    {
        private IReadOnlyList<Range<long>> rules;

        public FreshComparer(IReadOnlyList<Range<long>> rules)
        {
            this.rules = rules;
        }

        public bool IsFresh(long ingredientId)
        {
            return rules.Any(r => r.Contains(ingredientId));
        }
    }

    public IEnumerable<long> GetFreshIngredients(IReadOnlyList<long> ingredients)
    {
        return ingredients.Where(i => FreshRanges.Any(r => r.Contains(i)));
    }

    public IEnumerable<string> MergeRangesRetryOriginal()
    {
        var ranges = FreshRanges.OrderBy(a => a.Start).ToList();
        do
        {
            FreshRanges = ranges;
            ranges = FreshRanges.OrderBy(a => a.Start).Aggregate<Range<long>, List<Range<long>>>([FreshRanges[0]],
                (accum, second) =>
                {
                    var first = accum[^1];
                    var union = first.Union(second);
                    var intersects = union is not null;
                    return intersects
                        ? [.. accum[..^1], union!.Value]
                        : [.. accum[..^1], first, second];
                });
            yield return $"had {FreshRanges.Count} ranges have {ranges.Count}";
        }
        while (ranges.Count < FreshRanges.Count);
    }

    public IEnumerable<string> MergeRanges()
    {
        var ranges = FreshRanges.OrderBy(a => a.Start).ToList();
        List<Range<long>> merged = [ranges[0]];

        foreach (var curr in ranges[1..])
        {
            var last = merged[^1];
            if (curr.Intersects(last))
                merged[^1] = curr.Union(last)!.Value;
            else
                merged.Add(curr);
            yield return $"had {FreshRanges.Count} ranges have {merged.Count}";
        }
        FreshRanges = merged;
    }

    public long TotalFreshIds => FreshRanges.Sum(a => a.Length);
}
