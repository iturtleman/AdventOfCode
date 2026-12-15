namespace AdventOfCode2026.Puzzle7;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using Microsoft.Z3;

public static class Puzzle07er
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
    public static Puzzle07Result Part1(IReadOnlyList<Clue> clues)
    {
        var clueByKey = clues
        .GroupBy(clue => clue.Name)
            .ToDictionary(grp => grp.Key, grp => (IReadOnlyCollection<Clue>)[.. grp]);

        var shovelPos = ResolvePosition("SHOVEL", clueByKey);

        return new Puzzle07Result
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
    /// The ways Part 2 solves the clues, in the order they run. The first one's position is the answer.
    /// </summary>
    public static readonly IReadOnlyList<(string Method, Func<string, IReadOnlyList<Clue>, Position<long>?> Solve)> Solvers =
    [
        ("Gauss-Jordan", SolvePosition),
        ("Z3", SolvePositionZ3),
        ("Propagation", Puzzle07Propagation.SolvePosition),
    ];

    /// <summary>
    /// Where <see cref="BuriedUnder"/> is. Read forwards, the clues can't reach it, but every clue is an equation
    /// that works both ways, so solving them all together pins it down. Runs every <see cref="Solvers"/> entry and
    /// records each one's position and time; the answer is the first's.
    /// </summary>
    public static Puzzle07Result Part2(IReadOnlyList<Clue> clues)
    {
        var solutions = Solvers
            .Select(solver => Timed(solver.Method, () => solver.Solve(BuriedUnder, clues)))
            .ToList();

        return new Puzzle07Result
        {
            Answer = solutions[0].Answer ?? throw new InvalidOperationException($"The clues don't pin down {BuriedUnder}."),
            Clues = clues,
            Solutions = solutions,
            SharedLabels = Puzzle07Propagation.SharedLabels(clues, Puzzle07Propagation.Propagate(clues)),
        };
    }

    /// <summary>
    /// Run <paramref name="solve"/> and time it.
    /// </summary>
    private static SolverResult Timed(string method, Func<Position<long>?> solve)
    {
        var stopwatch = Stopwatch.StartNew();
        var answer = solve();
        return new SolverResult { Method = method, Answer = answer, Elapsed = stopwatch.Elapsed };
    }

    /// <summary>
    /// The same equations as <see cref="SolvePosition"/>, handed to Z3 instead. Z3 finds one solution; the target is
    /// fixed if adding "the target is anywhere else" leaves no solution. Solved over the reals: the free names can
    /// need half-units even when the target comes out whole. Returns null when it isn't fixed. Throws if it is fixed
    /// at a fraction.
    /// </summary>
    public static Position<long>? SolvePositionZ3(string target, IReadOnlyList<Clue> clues)
    {
        using var ctx = new Context();
        var names = clues
            .SelectMany(clue => Sources(clue).Append(clue.Name))
            .ToHashSet();
        var axes = new[]
        {
            new Z3Axis { Variables = names.ToDictionary(name => name, name => (ArithExpr)ctx.MkRealConst($"{name}.x")), Of = position => position.X },
            new Z3Axis { Variables = names.ToDictionary(name => name, name => (ArithExpr)ctx.MkRealConst($"{name}.y")), Of = position => position.Y },
        };

        var solver = ctx.MkSolver();
        solver.Add(clues.SelectMany(clue => axes.Select(axis => Z3Equation(ctx, clue, axis))).ToArray());

        return names.Contains(target) && solver.Check() == Status.SATISFIABLE
            ? Z3OnlySolution(ctx, solver, axes.Select(axis => axis.Variables[target]).ToList())
            : null;
    }

    /// <summary>
    /// The solver's value for <paramref name="target"/>, if ruling it out leaves no solution.
    /// </summary>
    private static Position<long>? Z3OnlySolution(Context ctx, Solver solver, IReadOnlyList<ArithExpr> target)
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
    /// One clue as a Z3 equation on one axis.
    /// </summary>
    private static BoolExpr Z3Equation(Context ctx, Clue clue, Z3Axis axis)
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
    /// One axis of the Z3 equations: a solver variable per name, and how to read that axis from a position.
    /// </summary>
    private record Z3Axis
    {
        public required IReadOnlyDictionary<string, ArithExpr> Variables { get; init; }

        public required Func<Position<long>, long> Of { get; init; }
    }

    /// <summary>
    /// Gauss-Jordan: solve every clue at once as linear equations (x and y share the same left-hand side):
    /// <list type="bullet">
    /// <item>`N is at x,y`: N = (x, y)</item>
    /// <item>`N is dx,dy from F`: N - F = (dx, dy), which also gives F from N</item>
    /// <item>`N is between A and B`: 2N - A - B = 0, which also gives either end from the other two</item>
    /// </list>
    /// Many names stay free, but <paramref name="target"/> may still be fixed: after elimination its row has no free
    /// names left. Returns null when it isn't fixed. Throws if it is fixed at a fraction.
    /// </summary>
    public static Position<long>? SolvePosition(string target, IReadOnlyList<Clue> clues)
    {
        return Solve(clues).TryGetValue(target, out var row) && row.Coefficients.Count == 1
            ? row.X.IsInteger && row.Y.IsInteger
                ? new Position<long>((long)row.X.Numerator, (long)row.Y.Numerator)
                : throw new InvalidOperationException($"The clues put {target} at a fraction: {row.X},{row.Y}.")
            : null;
    }

    /// <summary>
    /// Gauss-Jordan elimination, one clue at a time. The result maps each pivot name to its row, scaled so the pivot
    /// has coefficient 1 and with every other pivot eliminated, so a row's other names are all free. A row that is
    /// just its pivot is that name's position. Mutable locals are kept inside this function.
    /// </summary>
    private static IReadOnlyDictionary<string, LinearEquation> Solve(IReadOnlyList<Clue> clues)
    {
        var pivots = new Dictionary<string, LinearEquation>();
        foreach (var equation in clues.Select(ToEquation))
        {
            // Pivot rows hold only their pivot and free names, so substituting each one never brings another pivot back.
            var reduced = equation.Coefficients.Keys
                .Where(pivots.ContainsKey)
                .ToList()
                .Aggregate(equation, (row, name) => row.Minus(pivots[name], row.Coefficients[name]));

            if (reduced.Coefficients.Count > 0)
            {
                var pivot = reduced.Coefficients.Keys.Min(StringComparer.Ordinal)!;
                var normalized = reduced.DividedBy(reduced.Coefficients[pivot]);
                var rowsUsingPivot = pivots
                    .Where(entry => entry.Value.Coefficients.ContainsKey(pivot))
                    .ToList();
                foreach (var (name, row) in rowsUsingPivot)
                {
                    pivots[name] = row.Minus(normalized, row.Coefficients[pivot]);
                }

                pivots[pivot] = normalized;
            }
            else if (reduced.X.IsZero == false || reduced.Y.IsZero == false)
            {
                // 0 = non-zero. (0 = 0 means the clue was already implied by earlier ones.)
                throw new InvalidOperationException($"The clues contradict each other at: {equation}");
            }
        }

        return pivots;
    }

    /// <summary>
    /// One clue as a linear equation. Terms naming the same thing twice (`A is between B and B`) are combined.
    /// </summary>
    internal static LinearEquation ToEquation(Clue clue)
    {
        var (terms, right) = clue switch
        {
            AtClue at => (new[] { (Name: at.Name, Coefficient: 1L) }, at.Position),
            OffsetClue offset => (new[] { (Name: offset.Name, Coefficient: 1L), (Name: offset.From, Coefficient: -1L) }, offset.Offset),
            BetweenClue between => (new[] { (Name: between.Name, Coefficient: 2L), (Name: between.First, Coefficient: -1L), (Name: between.Second, Coefficient: -1L) }, new Position<long>(0, 0)),
            _ => throw new InvalidOperationException($"Unknown clue type: {clue.GetType().Name}"),
        };

        return new LinearEquation
        {
            Coefficients = terms
                .GroupBy(term => term.Name, term => term.Coefficient)
                .Where(group => group.Sum() != 0)
                .ToDictionary(group => group.Key, group => (Rational)group.Sum()),
            X = right.X,
            Y = right.Y,
        };
    }
}

/// <summary>
/// Σ coefficient × name = (X, Y): one equation shared by both axes, with a right-hand side for each.
/// Only non-zero coefficients are stored.
/// </summary>
public record LinearEquation
{
    public required IReadOnlyDictionary<string, Rational> Coefficients { get; init; }

    public required Rational X { get; init; }

    public required Rational Y { get; init; }

    /// <summary>
    /// This equation minus <paramref name="factor"/> × <paramref name="other"/>, dropping names that cancel out.
    /// </summary>
    public LinearEquation Minus(LinearEquation other, Rational factor)
    {
        return new LinearEquation
        {
            Coefficients = Coefficients.Keys
                .Union(other.Coefficients.Keys)
                .Select(name => (Name: name, Value: Coefficient(name) - factor * other.Coefficient(name)))
                .Where(term => term.Value.IsZero == false)
                .ToDictionary(term => term.Name, term => term.Value),
            X = X - factor * other.X,
            Y = Y - factor * other.Y,
        };
    }

    /// <summary>
    /// Every coefficient and both right-hand sides divided by <paramref name="divisor"/>.
    /// </summary>
    public LinearEquation DividedBy(Rational divisor)
    {
        return new LinearEquation
        {
            Coefficients = Coefficients.ToDictionary(term => term.Key, term => term.Value / divisor),
            X = X / divisor,
            Y = Y / divisor,
        };
    }

    private Rational Coefficient(string name)
    {
        return Coefficients.TryGetValue(name, out var value)
            ? value
            : Rational.Zero;
    }

    public override string ToString() =>
        $"{string.Join(" + ", Coefficients.Select(term => $"{term.Value}·{term.Key}"))} = ({X}, {Y})";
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
public record Puzzle07Result
{
    /// <summary>
    /// The puzzle answer.
    /// </summary>
    public required Position<long> Answer { get; init; }

    /// <summary>
    /// The clues that were solved.
    /// </summary>
    public required IReadOnlyList<Clue> Clues { get; init; }

    /// <summary>
    /// Part 2 only: each solver's position and how long it took.
    /// </summary>
    public IReadOnlyList<SolverResult> Solutions { get; init; } = [];

    /// <summary>
    /// Part 2 only: positions more than one name ends up at, from <see cref="Puzzle07Propagation"/>.
    /// </summary>
    public IReadOnlyList<SharedLabel> SharedLabels { get; init; } = [];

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

/// <summary>
/// One Part 2 solver's position for the target (null if it isn't pinned down) and how long it took.
/// </summary>
public record SolverResult
{
    public required string Method { get; init; }

    public required Position<long>? Answer { get; init; }

    public required TimeSpan Elapsed { get; init; }

    public override string ToString()
    {
        return Answer is { } answer
            ? $"{Method} {answer.X},{answer.Y} in {Elapsed.TotalMilliseconds:F1} ms"
            : $"{Method} not pinned down, {Elapsed.TotalMilliseconds:F1} ms";
    }
}
