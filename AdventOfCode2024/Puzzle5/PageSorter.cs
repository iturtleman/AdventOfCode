namespace AdventOfCode2024;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

public class PageSorter
{
    public IReadOnlyList<IReadOnlyList<int>> Edits { get; }

    public IReadOnlyList<PageRule> Rules { get; }
    private PageRuleComparer RuleChecker { get; }

    public PageSorter(string input)
    {
        var splitty = input.Split("\n\n");

        Rules = splitty[0]
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(ToPageOrderRule)
            .ToList();

        RuleChecker = new PageRuleComparer(Rules);

        Edits = splitty[1]
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Split(',')
            .Select(int.Parse).ToList())
            .ToList();
    }

    public PageRule ToPageOrderRule(string line)
    {
        var splitty = line.Split('|').Select(int.Parse).ToArray();
        return new PageRule(splitty[0], splitty[1]);
    }

    public record PageRule(int before, int after)
    {
    }

    public OrderContext OrderCorrectly(OrderContext ctx)
    {
        var orderedEdits = ctx.Edits.OrderBy(a => a, this.RuleChecker).ToList();
        return new OrderContext(orderedEdits)
        {
            IsOrderedCorrectly = true,
            ApplicableFirstRules = RuleChecker.FirstRules.Where(kvp => ctx.Edits.Contains(kvp.Key)).OrderBy(kvp => kvp.Key).ToDictionary(kvp => kvp.Key, kvp => kvp.Value),
            ApplicableAfterRules = RuleChecker.AfterRules.Where(kvp => ctx.Edits.Contains(kvp.Key)).OrderBy(kvp => kvp.Key).ToDictionary(kvp => kvp.Key, kvp => kvp.Value),
        };
    }

    public OrderContext CheckOrderedByRules(IReadOnlyList<int> edits)
    {
        var initial = new OrderContext(edits)
        {
            IsOrderedCorrectly = false,
            ApplicableFirstRules = RuleChecker.FirstRules.Where(kvp => edits.Contains(kvp.Key)).OrderBy(kvp => kvp.Key).ToDictionary(kvp => kvp.Key, kvp => kvp.Value),
            ApplicableAfterRules = RuleChecker.AfterRules.Where(kvp => edits.Contains(kvp.Key)).OrderBy(kvp => kvp.Key).ToDictionary(kvp => kvp.Key, kvp => kvp.Value),
        };
        var ordered = OrderCorrectly(initial);
        var correct = initial.Equals(ordered);
        return initial with
        {
            IsOrderedCorrectly = correct,
        };
    }

    public sealed record OrderContext
    {
        public OrderContext(IReadOnlyList<int> edits)
        {
            Edits = edits.ToHashSet();
            MiddleNumber = edits.Skip(edits.Count / 2).First();
        }
        public IReadOnlySet<int> Edits { get; }
        public required bool IsOrderedCorrectly { get; init; }
        public int MiddleNumber { get; }
        public required IReadOnlyDictionary<int, IReadOnlySet<int>> ApplicableFirstRules { get; init; }
        public required IReadOnlyDictionary<int, IReadOnlySet<int>> ApplicableAfterRules { get; init; }

        public bool Equals(OrderContext? other)
        {
            return other?.Edits.SequenceEqual(Edits) ?? false;
        }

        public override int GetHashCode()
        {
            return Edits.GetHashCode();
        }
    }

    private class PageRuleComparer : IComparer<int>
    {
        private IReadOnlyList<PageRule> rules;
        public IReadOnlyDictionary<int, IReadOnlySet<int>> FirstRules { get; }
        public IReadOnlyDictionary<int, IReadOnlySet<int>> AfterRules { get; }

        public PageRuleComparer(IReadOnlyList<PageRule> rules)
        {
            this.rules = rules;

            FirstRules = rules
                .GroupBy(a => a.before)
                .ToDictionary(grp => grp.Key, grp => (IReadOnlySet<int>)grp.Select(r => r.after).OrderBy(a=>a).ToHashSet());
            AfterRules = rules
                .GroupBy(a => a.after)
                .ToDictionary(grp => grp.Key, grp => (IReadOnlySet<int>)grp.Select(r => r.before).OrderBy(a => a).ToHashSet());
        }

        public int Compare(int x, int y)
        {
            if (FirstRules.TryGetValue(x, out var fr) && fr.Contains(y))
            {
                return -1;
            }
            if (AfterRules.TryGetValue(x, out var ar) && ar.Contains(y))
            {
                return 1;
            }
            return 0;
        }
    }
}
