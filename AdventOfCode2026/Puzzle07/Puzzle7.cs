namespace AdventOfCode2026.Puzzle7;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.Json;
using Microsoft.Z3;

public static class Puzzle7er
{
    /// <summary>
    /// One <see cref="Clue"/> per non-empty line.
    /// </summary>
    public static IReadOnlyList<Clue> Parse(string input)
    {
        return input
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(Clue.Parse)
            .ToList();
    }

    /// <summary>
    /// TODO: part 1 rules.
    /// </summary>
    public static Puzzle7Result Part1(IReadOnlyList<Clue> clues)
    {
        var clueByKey = clues
        .GroupBy(clue => clue.Name)
            .ToDictionary(grp => grp.Key, grp => (IReadOnlyCollection<Clue>)[.. grp]);

        var shovelPos = ResolvePosition("SHOVEL", clueByKey);

        return new Puzzle7Result
        {
            Answer = shovelPos ?? throw new ArgumentNullException("no answer found"),
            Clues = clues
        };
    }

    private static Position<long>? ResolvePosition(string target, Dictionary<string, IReadOnlyCollection<Clue>> clueByKey)
    {
        if (clueByKey.TryGetValue(target, out var targetClues))
        {
            foreach (var targetClue in targetClues)
            {
                switch (targetClue)
                {
                    case AtClue atClue:
                        return atClue.Position;
                    case OffsetClue offsetClue:
                        var fromPos = ResolvePosition(offsetClue.From, clueByKey);
                        if (fromPos is not null)
                        {
                            return fromPos.Value + offsetClue.Offset;
                        }
                        break;
                    case BetweenClue betweenClue:
                        var firstPos = ResolvePosition(betweenClue.First, clueByKey);
                        var secondPos = ResolvePosition(betweenClue.Second, clueByKey);
                        if (firstPos is not null && secondPos is not null)
                            return new Position<long>(
                                (firstPos.Value.X + secondPos.Value.X) / 2,
                                (firstPos.Value.Y + secondPos.Value.Y) / 2,
                                (firstPos.Value.Z + secondPos.Value.Z) / 2
                            );
                        break;
                    default:
                        throw new InvalidOperationException($"Unknown clue type: {targetClue.GetType().Name}");
                }
            }
        }

        return null;
    }

    /// <summary>
    /// Where <paramref name="clue"/> puts its name, or null while something it refers to isn't known yet.
    /// "Between" is the midpoint, rounded toward zero like <see cref="ResolvePosition"/>.
    /// </summary>
    private static Position<long>? TryResolvePosition(Clue clue, IReadOnlyDictionary<string, Position<long>> known)
    {
        return clue switch
        {
            AtClue at => at.Position,
            OffsetClue offset when known.TryGetValue(offset.From, out var from) => from + offset.Offset,
            BetweenClue between when known.TryGetValue(between.First, out var first) && known.TryGetValue(between.Second, out var second)
                => new Position<long>((first.X + second.X) / 2, (first.Y + second.Y) / 2, (first.Z + second.Z) / 2),
            _ => null,
        };
    }

    /// <summary>
    /// Every name the clues can place, for drawing. Works outward a round at a time: a clue places its name once
    /// everything it refers to is placed (an <see cref="AtClue"/> needs nothing). Names that can never be placed,
    /// such as `G` in the example (`H` is never given), are left out.
    /// </summary>
    public static IReadOnlyDictionary<string, Position<long>> ResolveAll(IReadOnlyList<Clue> clues)
    {
        var cluesByName = clues
            .GroupBy(clue => clue.Name)
            .ToList();

        return Resolutions(cluesByName).Last();
    }

    /// <summary>
    /// The known positions after each round, until a round places nothing new.
    /// </summary>
    private static IEnumerable<IReadOnlyDictionary<string, Position<long>>> Resolutions(IReadOnlyList<IGrouping<string, Clue>> cluesByName)
    {
        IReadOnlyDictionary<string, Position<long>> known = new Dictionary<string, Position<long>>();
        var placed = 1;
        while (placed > 0)
        {
            yield return known;
            var next = cluesByName
                .ExceptBy(known.Keys, group => group.Key)
                .Select(group => (Name: group.Key, Position: group.Select(clue => TryResolvePosition(clue, known)).FirstOrDefault(position => position is not null)))
                .Where(entry => entry.Position is not null)
                .ToDictionary(entry => entry.Name, entry => entry.Position!.Value);
            placed = next.Count;
            known = known.Concat(next).ToDictionary();
        }
    }

    /// <summary>
    /// The names a clue works its position out from: none for <see cref="AtClue"/>, one for <see cref="OffsetClue"/>,
    /// two for <see cref="BetweenClue"/>.
    /// </summary>
    public static IReadOnlyList<string> Sources(Clue clue)
    {
        return clue switch
        {
            OffsetClue offset => [offset.From],
            BetweenClue between => [between.First, between.Second],
            _ => [],
        };
    }

    /// <summary>
    /// Every named item <see cref="ResolveAll"/> couldn't place, with what it is waiting on and, following those
    /// back, which names are never given a clue at all (the root cause). An empty <see cref="UnplacedItem.NeverGiven"/>
    /// means the item only waits on a loop of items that refer to each other.
    /// </summary>
    public static IReadOnlyList<UnplacedItem> Unplaced(IReadOnlyList<Clue> clues, IReadOnlyDictionary<string, Position<long>> positions)
    {
        var cluesByName = clues.ToLookup(clue => clue.Name);

        IEnumerable<string> WaitingOn(string name) =>
            cluesByName[name]
                .SelectMany(Sources)
                .Except(positions.Keys)
                .Distinct();

        return cluesByName
            .ExceptBy(positions.Keys, group => group.Key)
            .Select(group => new UnplacedItem
            {
                Name = group.Key,
                Clues = group.ToList(),
                WaitingOn = WaitingOn(group.Key).Order().ToList(),
                NeverGiven = Reachable(group.Key, WaitingOn)
                    .Where(name => cluesByName.Contains(name) == false)
                    .Order()
                    .ToList(),
            })
            .OrderBy(item => item.Name)
            .ToList();
    }

    /// <summary>
    /// <paramref name="start"/> and every name reachable from it through <paramref name="next"/>.
    /// </summary>
    private static IReadOnlySet<string> Reachable(string start, Func<string, IEnumerable<string>> next)
    {
        var seen = new HashSet<string> { start };
        IReadOnlyList<string> frontier = [start];
        while (frontier.Count > 0)
        {
            frontier = frontier
                .SelectMany(next)
                .Where(seen.Add)
                .ToList();
        }

        return seen;
    }

    /// <summary>
    /// The item Part 2 asks for: the barrel is buried under the giant X.
    /// </summary>
    public const string BuriedUnder = "X";

    /// <summary>
    /// Where <see cref="BuriedUnder"/> is. Read forwards, the clues can't reach it, but every clue is an equation
    /// that works both ways, so solving them all together pins it down.
    /// </summary>
    public static Puzzle7Result Part2(IReadOnlyList<Clue> clues)
    {
        return new Puzzle7Result
        {
            Answer = SolvePosition(BuriedUnder, clues) ?? throw new InvalidOperationException($"The clues don't pin down {BuriedUnder}."),
            Clues = clues,
        };
    }

    /// <summary>
    /// Solve every clue at once as equations, on X and Y separately:
    /// <list type="bullet">
    /// <item>`N is at x,y`: N = (x, y)</item>
    /// <item>`N is dx,dy from F`: N = F + (dx, dy), which also gives F = N - (dx, dy)</item>
    /// <item>`N is between A and B`: 2N = A + B, which also gives A = 2N - B and B = 2N - A</item>
    /// </list>
    /// Many names stay free, but <paramref name="target"/> may still be fixed. Returns its position only when it is
    /// the same in every solution, otherwise null. Solved over the reals: the free names can need half-units even when
    /// the target comes out whole.
    /// </summary>
    public static Position<long>? SolvePosition(string target, IReadOnlyList<Clue> clues)
    {
        using var ctx = new Context();
        var names = clues
            .SelectMany(clue => Sources(clue).Append(clue.Name))
            .ToHashSet();
        var axes = new[]
        {
            new Axis { Variables = names.ToDictionary(name => name, name => (ArithExpr)ctx.MkRealConst($"{name}.x")), Of = position => position.X },
            new Axis { Variables = names.ToDictionary(name => name, name => (ArithExpr)ctx.MkRealConst($"{name}.y")), Of = position => position.Y },
        };

        var solver = ctx.MkSolver();
        solver.Add(clues.SelectMany(clue => axes.Select(axis => Equation(ctx, clue, axis))).ToArray());

        return names.Contains(target) && solver.Check() == Status.SATISFIABLE
            ? IsOnlySolution(ctx, solver, axes.Select(axis => axis.Variables[target]).ToList())
            : null;
    }

    /// <summary>
    /// The solver's value for <paramref name="target"/>, if ruling it out leaves no solution.
    /// </summary>
    private static Position<long>? IsOnlySolution(Context ctx, Solver solver, IReadOnlyList<ArithExpr> target)
    {
        var values = target
            .Select(variable => (RatNum)solver.Model.Eval(variable, true))
            .ToList();
        solver.Add(ctx.MkOr(target.Zip(values, (variable, value) => ctx.MkNot(ctx.MkEq(variable, value)))));

        return solver.Check() == Status.UNSATISFIABLE
            ? values.All(value => value.Denominator.BigInteger.IsOne)
                ? new Position<long>((long)values[0].Numerator.BigInteger, (long)values[1].Numerator.BigInteger)
                : throw new InvalidOperationException($"The clues put it at a fraction: {values[0]},{values[1]}.")
            : null;
    }

    /// <summary>
    /// One clue as an equation on one axis.
    /// </summary>
    private static BoolExpr Equation(Context ctx, Clue clue, Axis axis)
    {
        return clue switch
        {
            AtClue at => ctx.MkEq(axis.Variables[at.Name], ctx.MkReal(axis.Of(at.Position))),
            OffsetClue offset => ctx.MkEq(axis.Variables[offset.Name], ctx.MkAdd(axis.Variables[offset.From], ctx.MkReal(axis.Of(offset.Offset)))),
            BetweenClue between => ctx.MkEq(ctx.MkMul(ctx.MkReal(2), axis.Variables[between.Name]), ctx.MkAdd(axis.Variables[between.First], axis.Variables[between.Second])),
            _ => throw new InvalidOperationException($"Unknown clue type: {clue.GetType().Name}"),
        };
    }

    /// <summary>
    /// One axis of the equations: a solver variable per name, and how to read that axis from a position.
    /// </summary>
    private record Axis
    {
        public required IReadOnlyDictionary<string, ArithExpr> Variables { get; init; }

        public required Func<Position<long>, long> Of { get; init; }
    }
}

/// <summary>
/// One line of the input: where the named thing is, either outright or relative to other named things.
/// </summary>
public abstract record Clue
{
    /// <summary>
    /// The thing this clue places, e.g. `A` or `SHOVEL`.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Parse one of
    /// <list type="bullet">
    /// <item>`A is at 10606,13707`</item>
    /// <item>`B is +17,-161 from A`</item>
    /// <item>`D is between E and B`</item>
    /// </list>
    /// </summary>
    public static Clue Parse(string line)
    {
        return line.Split(' ') switch
        {
        [var name, "is", "at", var position] => new AtClue { Name = name, Position = Position<long>.Parse(position) },
        [var name, "is", var offset, "from", var from] => new OffsetClue { Name = name, Offset = Position<long>.Parse(offset), From = from },
        [var name, "is", "between", var first, "and", var second] => new BetweenClue { Name = name, First = first, Second = second },
            _ => throw new FormatException($"Unrecognised clue: {line}"),
        };
    }

}

/// <summary>
/// `A is at 10606,13707`.
/// </summary>
public record AtClue : Clue
{
    public required Position<long> Position { get; init; }

    public override string ToString() => $"{Name} is at {Position.X},{Position.Y}";
}

/// <summary>
/// `B is +17,-161 from A`: B = A + offset.
/// </summary>
public record OffsetClue : Clue
{
    public required Position<long> Offset { get; init; }

    public required string From { get; init; }

    public override string ToString() => $"{Name} is {Offset.X:+0;-0;+0},{Offset.Y:+0;-0;+0} from {From}";
}

/// <summary>
/// `D is between E and B`.
/// </summary>
public record BetweenClue : Clue
{
    public required string First { get; init; }

    public required string Second { get; init; }

    public override string ToString() => $"{Name} is between {First} and {Second}";
}

/// <summary>
/// Answer for one part, plus whatever context is useful in the UI's debug view and test failure messages.
/// </summary>
public record Puzzle7Result
{
    /// <summary>
    /// The puzzle answer.
    /// </summary>
    public required Position<long> Answer { get; init; }

    /// <summary>
    /// The clues that were solved.
    /// </summary>
    public required IReadOnlyList<Clue> Clues { get; init; }

    public override string ToString() => JsonSerializer.Serialize(this);
}

/// <summary>
/// A named item that couldn't be placed, and why.
/// </summary>
public record UnplacedItem
{
    /// <summary>
    /// The item.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Every clue about it.
    /// </summary>
    public required IReadOnlyList<Clue> Clues { get; init; }

    /// <summary>
    /// The names its clues refer to that aren't placed.
    /// </summary>
    public required IReadOnlyList<string> WaitingOn { get; init; }

    /// <summary>
    /// Following <see cref="WaitingOn"/> back: the names no clue gives at all. Empty when it only waits on a loop.
    /// </summary>
    public required IReadOnlyList<string> NeverGiven { get; init; }
}
