namespace AdventOfCode2026.Puzzle7;

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

/// <summary>
/// The third way to solve the clues: keep a record per name saying where it is, and update those records as
/// clues resolve. A name is either a root, whose position may be known (<see cref="Network.Fixed"/>), or linked to
/// another name at a fixed offset (<see cref="Network.Links"/>, e.g. "KW is FQJW + (0, 0)"). Following links leads
/// to a root, so every name linked to a fixed root is placed.
/// <para>
/// Each round rewrites every clue in terms of roots (<see cref="Network.Reduce"/>) and applies what it now says:
/// <list type="bullet">
/// <item>one root left (`2·R = 10`): fix that root's position</item>
/// <item>two roots with opposite coefficients (`R − S = 4`): link R to S at that offset</item>
/// <item>anything else: still stuck</item>
/// </list>
/// When a round changes nothing, pairs of stuck clues are combined to cancel a shared root, and the same two
/// rules are tried on the result. That is how two clues about MKVN, neither useful alone, give KW = FQJW.
/// It stops when that changes nothing either.
/// </para>
/// </summary>
public static class Puzzle07Propagation
{
    /// <summary>
    /// Where <paramref name="target"/> is, if propagation fixes it. Null when it doesn't; throws if it is a fraction.
    /// </summary>
    public static Position<long>? SolvePosition(string target, IReadOnlyList<Clue> clues)
    {
        return Propagate(clues).PositionOf(target) is { } position
            ? position.X.IsInteger && position.Y.IsInteger
                ? new Position<long>((long)position.X.Numerator, (long)position.Y.Numerator)
                : throw new InvalidOperationException($"The clues put {target} at a fraction: {position}.")
            : null;
    }

    /// <summary>
    /// The records once no rule changes anything.
    /// </summary>
    public static Network Propagate(IReadOnlyList<Clue> clues)
    {
        var equations = clues
            .Select(Puzzle07er.ToEquation)
            .ToList();

        return Rounds(equations).Last();
    }

    /// <summary>
    /// Every placed position that more than one name ends up at, ordered by position.
    /// </summary>
    public static IReadOnlyList<SharedLabel> SharedLabels(IReadOnlyList<Clue> clues, Network network)
    {
        return clues
            .SelectMany(clue => Puzzle07er.Sources(clue).Append(clue.Name))
            .Distinct()
            .Select(name => (Name: name, Position: network.PositionOf(name)))
            .Where(entry => entry.Position is not null)
            .GroupBy(entry => entry.Position!.Value, entry => entry.Name)
            .Where(group => group.Count() > 1)
            .Select(group => new SharedLabel { Position = group.Key, Names = group.Order(StringComparer.Ordinal).ToList() })
            .OrderBy(label => label.Position.X.ToDouble())
            .ThenBy(label => label.Position.Y.ToDouble())
            .ToList();
    }

    /// <summary>
    /// The records after each round, until a round neither fixes nor links anything.
    /// </summary>
    private static IEnumerable<Network> Rounds(IReadOnlyList<LinearEquation> equations)
    {
        var network = Network.Empty;
        var progress = -1;
        while (network.Progress > progress)
        {
            yield return network;
            progress = network.Progress;
            var afterClues = ApplyAll(network, equations);
            network = afterClues.Progress > progress
                ? afterClues
                : ApplyAll(afterClues, Combinations(Stuck(afterClues, equations)));
        }
    }

    private static Network ApplyAll(Network network, IEnumerable<LinearEquation> equations) =>
        equations.Aggregate(network, (current, equation) => current.Apply(equation));

    /// <summary>
    /// Clues that, in terms of roots, still mention more than one unplaced root.
    /// </summary>
    private static IReadOnlyList<LinearEquation> Stuck(Network network, IReadOnlyList<LinearEquation> equations)
    {
        return equations
            .Select(network.Reduce)
            .Where(equation => equation.Coefficients.Count > 1)
            .ToList();
    }

    /// <summary>
    /// For every pair of stuck clues sharing a root, the first minus the multiple of the second that cancels that
    /// root, kept when at most two roots are left (so <see cref="Network.Apply"/> may be able to use it).
    /// </summary>
    private static IEnumerable<LinearEquation> Combinations(IReadOnlyList<LinearEquation> stuck)
    {
        return stuck
            .SelectMany((first, index) => stuck
                .Skip(index + 1)
                .SelectMany(second => first.Coefficients.Keys
                    .Where(second.Coefficients.ContainsKey)
                    .Select(shared => first.Minus(second, first.Coefficients[shared] / second.Coefficients[shared]))))
            .Where(combined => combined.Coefficients.Count <= 2);
    }
}

/// <summary>
/// An exact x, y pair: positions and offsets in <see cref="Network"/>, which can be fractions part way through.
/// </summary>
public readonly record struct Point
{
    public required Rational X { get; init; }

    public required Rational Y { get; init; }

    public static Point Zero => new() { X = Rational.Zero, Y = Rational.Zero };

    public static Point operator +(Point left, Point right) => new() { X = left.X + right.X, Y = left.Y + right.Y };

    public static Point operator *(Rational factor, Point point) => new() { X = factor * point.X, Y = factor * point.Y };

    public override string ToString() => $"{X},{Y}";
}

/// <summary>
/// A name's record when it isn't a root: its position is <see cref="Parent"/>'s plus <see cref="Offset"/>.
/// </summary>
public record Link
{
    public required string Parent { get; init; }

    public required Point Offset { get; init; }
}

/// <summary>
/// Every name's record. Names in neither dictionary are roots with no known position yet.
/// </summary>
public record Network
{
    /// <summary>
    /// Names that are positioned relative to another name.
    /// </summary>
    public required ImmutableDictionary<string, Link> Links { get; init; }

    /// <summary>
    /// Roots whose position is known.
    /// </summary>
    public required ImmutableDictionary<string, Point> Fixed { get; init; }

    public static Network Empty => new()
    {
        Links = ImmutableDictionary<string, Link>.Empty,
        Fixed = ImmutableDictionary<string, Point>.Empty,
    };

    /// <summary>
    /// Grows by one with every link or fix, so a round that leaves it unchanged changed nothing.
    /// </summary>
    public int Progress => Links.Count + Fixed.Count;

    /// <summary>
    /// The root <paramref name="name"/> leads to, and its offset from that root.
    /// </summary>
    public (string Root, Point Offset) Find(string name)
    {
        var root = name;
        var offset = Point.Zero;
        while (Links.TryGetValue(root, out var link))
        {
            offset += link.Offset;
            root = link.Parent;
        }

        return (root, offset);
    }

    /// <summary>
    /// Where <paramref name="name"/> is, or null if its root isn't fixed.
    /// </summary>
    public Point? PositionOf(string name)
    {
        var (root, offset) = Find(name);
        return Fixed.TryGetValue(root, out var position)
            ? position + offset
            : null;
    }

    /// <summary>
    /// <paramref name="equation"/> with each name replaced by its root plus offset, and fixed roots moved to the
    /// right-hand side, so only unplaced roots are left.
    /// </summary>
    public LinearEquation Reduce(LinearEquation equation)
    {
        var terms = equation.Coefficients
            .Select(term => (Coefficient: term.Value, Found: Find(term.Key)))
            .ToList();
        var known = terms.Aggregate(Point.Zero, (sum, term) => sum + term.Coefficient * KnownPart(term.Found.Root, term.Found.Offset));

        return new LinearEquation
        {
            Coefficients = terms
                .Where(term => Fixed.ContainsKey(term.Found.Root) == false)
                .GroupBy(term => term.Found.Root, term => term.Coefficient)
                .Select(group => (Root: group.Key, Coefficient: group.Aggregate(Rational.Zero, (sum, coefficient) => sum + coefficient)))
                .Where(group => group.Coefficient.IsZero == false)
                .ToDictionary(group => group.Root, group => group.Coefficient),
            X = equation.X - known.X,
            Y = equation.Y - known.Y,
        };
    }

    /// <summary>
    /// The part of a name's position that is already a number: its offset from its root, plus the root's position
    /// when that is fixed.
    /// </summary>
    private Point KnownPart(string root, Point offset)
    {
        return Fixed.TryGetValue(root, out var position)
            ? position + offset
            : offset;
    }

    /// <summary>
    /// Update the records with what <paramref name="equation"/> says, once reduced: fix a root, link two roots, or
    /// nothing. Throws if it reduces to 0 = non-zero.
    /// </summary>
    public Network Apply(LinearEquation equation)
    {
        var reduced = Reduce(equation);
        var terms = reduced.Coefficients.ToList();
        var right = new Point { X = reduced.X, Y = reduced.Y };

        return terms switch
        {
            [] => reduced.X.IsZero && reduced.Y.IsZero
                ? this
                : throw new InvalidOperationException($"The clues contradict each other at: {equation}"),
            [var only] => this with { Fixed = Fixed.Add(only.Key, Rational.One / only.Value * right) },
            [var first, var second] when (first.Value + second.Value).IsZero
                => this with { Links = Links.Add(first.Key, new Link { Parent = second.Key, Offset = Rational.One / first.Value * right }) },
            _ => this,
        };
    }
}

/// <summary>
/// A position that more than one name ends up at.
/// </summary>
public record SharedLabel
{
    public required Point Position { get; init; }

    public required IReadOnlyList<string> Names { get; init; }

    public override string ToString() => $"{Position}: {string.Join(", ", Names)}";
}
