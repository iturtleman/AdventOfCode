namespace AdventOfCode2026.Puzzle6;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public static class Puzzle06er
{
    /// <summary>
    /// Each line is `light-neighbour,neighbour,...`. Connections are bi-directional, so `2-1` and `1-2` are the same edge
    /// and both lights list each other as neighbours.
    /// </summary>
    public static IReadOnlyDictionary<int, IReadOnlySet<int>> Parse(string input)
    {
        return input
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(line => line.Split('-'))
            .SelectMany(parts => parts[1]
                .Split(',')
                .Select(int.Parse)
                .Select(neighbour => (Light: int.Parse(parts[0]), Neighbour: neighbour)))
            .SelectMany(edge => new[] { edge, (Light: edge.Neighbour, Neighbour: edge.Light) })
            .ToLookup(edge => edge.Light, edge => edge.Neighbour)
            .ToDictionary(group => group.Key, group => (IReadOnlySet<int>)group.ToHashSet());
    }

    /// <summary>
    /// TODO: part 1 rules.
    /// </summary>
    public static Puzzle06Result Part1(IReadOnlyDictionary<int, IReadOnlySet<int>> connections)
    {
        var distanceToEdges = DistancesToEdge(connections);

        var lengthToEdge = connections.Keys
            .OrderByDescending(light => distanceToEdges[light])
            .First();

        return new Puzzle06Result
        {
            Answer = lengthToEdge,
            Connections = connections,
            DistanceToEdges = distanceToEdges,
        };
    }

    /// <summary>
    /// Each light's distance to the nearest edge light (fewer than 4 connections), found by a breadth-first search
    /// outward from every edge light at once: ring 0 is the edge, ring n is every light first reached in n steps.
    /// </summary>
    private static Dictionary<int, int> DistancesToEdge(IReadOnlyDictionary<int, IReadOnlySet<int>> connections)
    {
        var edge = connections
            .Where(kvp => kvp.Value.Count < 4)
            .Select(kvp => kvp.Key)
            .ToHashSet();

        return Rings(connections, edge)
            .SelectMany((ring, distance) => ring.Select(light => (Light: light, Distance: distance)))
            .ToDictionary(entry => entry.Light, entry => entry.Distance);
    }

    /// <summary>
    /// Breadth-first rings outward from <paramref name="start"/>; each light appears in exactly one ring.
    /// </summary>
    private static IEnumerable<IReadOnlySet<int>> Rings(IReadOnlyDictionary<int, IReadOnlySet<int>> connections, IReadOnlySet<int> start)
    {
        var seen = new HashSet<int>(start);
        var ring = start;
        while (ring.Count > 0)
        {
            yield return ring;
            ring = ring
                // get the ones we haven't seen yet
                .SelectMany(light => connections[light])
                .Where(seen.Add)
                .ToHashSet();
        }
    }

    /// <summary>
    /// Where lights 1, 2 and 3 go for the real input, and the light whose position is the answer.
    /// </summary>
    public static readonly GridAnchors Anchors = new()
    {
        Positions = new Dictionary<int, Position<int>>
        {
            [1] = new(47, 30),
            [2] = new(29, 59),
            [3] = new(56, 35),
        },
        Light = 2026,
    };

    /// <summary>
    ///  Where lights 1, 2 and 3 go for the example input, and the light whose position is the answer.
    /// </summary>
    public static readonly GridAnchors ExampleAnchors = new()
    {
        Positions = new Dictionary<int, Position<int>>
        {
            [1] = new(11, 20),
            [2] = new(10, 22),
            [3] = new(12, 20),
        },
        Light = 7,
    };

    /// <summary>
    /// The eight ways to flip and rotate a grid about the origin.
    /// </summary>
    private static readonly IReadOnlyList<Func<Position<int>, Position<int>>> Orientations =
    [
        p => new(p.X, p.Y),
        p => new(-p.Y, p.X),
        p => new(-p.X, -p.Y),
        p => new(p.Y, -p.X),
        p => new(-p.X, p.Y),
        p => new(p.Y, p.X),
        p => new(p.X, -p.Y),
        p => new(-p.Y, -p.X),
    ];

    /// <summary>
    /// Unfold the wires into a grid, then flip, rotate and shift it so the anchor lights land on their positions.
    /// The answer is where <see cref="GridAnchors.Light"/> ends up, as `x,y`.
    /// </summary>
    public static Puzzle06Part2Result Part2(IReadOnlyDictionary<int, IReadOnlySet<int>> connections, GridAnchors anchors)
    {
        var positions = FindOrientation(Unfold(connections), anchors.Positions);
        var answer = positions[anchors.Light];

        return new Puzzle06Part2Result
        {
            Answer = $"{answer.X},{answer.Y}",
            Positions = positions,
        };
    }

    /// <summary>
    /// The one flip/rotation plus shift that puts every anchor light on its position, applied to every light.
    /// Throws if no orientation fits (or more than one does).
    /// </summary>
    public static IReadOnlyDictionary<int, Position<int>> FindOrientation(IReadOnlyDictionary<int, Position<int>> layout, IReadOnlyDictionary<int, Position<int>> anchors)
    {
        var first = anchors.First();
        var (turn, offset) = Orientations
            .Select(turn => (Turn: turn, Offset: first.Value - turn(layout[first.Key])))
            .Single(orientation => anchors.All(anchor => (orientation.Turn(layout[anchor.Key]) + orientation.Offset) == anchor.Value));

        return layout.ToDictionary(light => light.Key, light => turn(light.Value) + offset);
    }

    /// <summary>
    /// Lay the lights out on a unit grid in some orientation, growing outward from one square a round at a time
    /// (see <see cref="PlaceMoreLightsInGrid"/>). Throws if some light can't be placed or a wire isn't one unit long.
    /// </summary>
    public static IReadOnlyDictionary<int, Position<int>> Unfold(IReadOnlyDictionary<int, IReadOnlySet<int>> connections)
    {
        var layout = Layouts(connections, SeedSquare(connections)).Last();

        return layout.Count == connections.Count
            ? connections.All(light => light.Value.All(neighbour => layout[light.Key].DistanceSquared(layout[neighbour]) == 1))
                ? layout
                : throw new InvalidOperationException("The unfolded grid has a wire that isn't one unit long.")
            : throw new InvalidOperationException($"Only {layout.Count} of {connections.Count} lights could be placed on the grid.");
    }

    /// <summary>
    /// Any square a-b-d-c, placed at (0,0), (1,0), (1,1), (0,1).
    /// </summary>
    private static IReadOnlyDictionary<int, Position<int>> SeedSquare(IReadOnlyDictionary<int, IReadOnlySet<int>> connections)
    {
        var (a, b, c, d) = connections.Keys
            .Order()
            .SelectMany(a => connections[a]
                .SelectMany(b => connections[a]
                    .Where(c => b < c)
                    .SelectMany(c => connections[b]
                        .Intersect(connections[c])
                        .Except([a])
                        .Select(d => (a, b, c, d)))))
            .First();

        return new Dictionary<int, Position<int>>
        {
            [a] = new(0, 0),
            [b] = new(1, 0),
            [d] = new(1, 1),
            [c] = new(0, 1),
        };
    }

    /// <summary>
    /// The layout after each round of <see cref="PlaceMoreLightsInGrid"/>, until a round places nothing.
    /// </summary>
    private static IEnumerable<IReadOnlyDictionary<int, Position<int>>> Layouts(IReadOnlyDictionary<int, IReadOnlySet<int>> connections, IReadOnlyDictionary<int, Position<int>> seed)
    {
        var layout = seed;
        var placed = seed;
        while (placed.Count > 0)
        {
            yield return layout;
            placed = PlaceMoreLightsInGrid(connections, layout);
            layout = layout.Concat(placed).ToDictionary();
        }
    }

    /// <summary>
    /// Every unplaced light x that a placed neighbour p can position. In a grid of squares the only 4-cycles are
    /// the squares themselves, and each wire borders at most one square on each side, so:
    /// <list type="bullet">
    /// <item>Extend: x is in a square p-q-y-x with q placed, and the wire p-q also borders a placed square
    /// p-q-q'-b. That square is on the other side, so x continues the line b-p: x = p + (p - b).</item>
    /// <item>Complete: x closes a square p-q-r-x where p, q and r are placed: x = p + r - q.</item>
    /// </list>
    /// </summary>
    private static IReadOnlyDictionary<int, Position<int>> PlaceMoreLightsInGrid(IReadOnlyDictionary<int, IReadOnlySet<int>> connections, IReadOnlyDictionary<int, Position<int>> layout)
    {
        bool IsPlaced(int light) => layout.ContainsKey(light);

        bool HasOtherCommonNeighbour(int a, int b, int except, Func<int, bool> include) =>
            connections[a].Intersect(connections[b]).Except([except]).Any(include);

        var extended = connections.Keys
            // for each unplaced connection
            .Except(layout.Keys)
            .SelectMany(x => connections[x]
                // where we touch something already placed
                .Where(IsPlaced)
                .SelectMany(p => connections[p]
                    // where those connections can form a square with me
                    .Where(q => IsPlaced(q) && HasOtherCommonNeighbour(q, x, p, _ => true))
                    .SelectMany(q => connections[p]
                        // but not already a part of the current square
                        .Except([q])
                        // and that square's other neighbour is placed, so we can extend the grid with another rectangle
                        .Where(back => IsPlaced(back) && HasOtherCommonNeighbour(back, q, p, IsPlaced))
                        .Select(back => (Light: x, Position: layout[p] + (layout[p] - layout[back]))))));

        var completed = connections.Keys
            // for each unplaced connection
            .Except(layout.Keys)
            .SelectMany(x => connections[x]
                // where we touch something already placed
                .Where(IsPlaced)
                .SelectMany(p => connections[p]
                    // where those connections form a square with me
                    .Where(IsPlaced)
                    .SelectMany(q => connections[q]
                        // but not already a part of the current square
                        .Except([p])
                        // where it forms a completed square with x not double counting edges
                        .Where(r => IsPlaced(r) && connections[x].Contains(r))
                        .Select(r => (Light: x, Position: layout[p] + layout[r] - layout[q])))));

        return extended
            .Concat(completed)
            .DistinctBy(placement => placement.Light)
            .ToDictionary(placement => placement.Light, placement => placement.Position);
    }
}

/// <summary>
/// Where some lights must go to orient the grid, and which light's position is asked for.
/// </summary>
public record GridAnchors
{
    /// <summary>
    /// Light ID to the coordinates it must end up at.
    /// </summary>
    public required IReadOnlyDictionary<int, Position<int>> Positions { get; init; }

    /// <summary>
    /// The light whose coordinates are the answer.
    /// </summary>
    public required int Light { get; init; }
}

/// <summary>
/// Part 2's answer, `x,y`, plus every light's oriented position.
/// </summary>
public record Puzzle06Part2Result
{
    /// <summary>
    /// The asked-for light's coordinates as `x,y`.
    /// </summary>
    public required string Answer { get; init; }

    /// <summary>
    /// Every light's coordinates once the grid is oriented.
    /// </summary>
    public required IReadOnlyDictionary<int, Position<int>> Positions { get; init; }

    public override string ToString() => JsonSerializer.Serialize(this);
}

/// <summary>
/// Answer for one part, plus whatever context is useful in the UI's debug view and test failure messages.
/// </summary>
public record Puzzle06Result
{
    /// <summary>
    /// The puzzle answer.
    /// </summary>
    public required long Answer { get; init; }

    /// <summary>
    /// Each light's neighbours.
    /// </summary>
    public required IReadOnlyDictionary<int, IReadOnlySet<int>> Connections { get; init; }

    /// <summary>
    /// Distances to edges
    /// </summary>
    public required Dictionary<int, int> DistanceToEdges { get; init; }

    public override string ToString() => JsonSerializer.Serialize(this);
}
