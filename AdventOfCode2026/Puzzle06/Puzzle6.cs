namespace AdventOfCode2026.Puzzle6;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public static class Puzzle6er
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
    public static Puzzle6Result Part1(IReadOnlyDictionary<int, IReadOnlySet<int>> connections)
    {
        var distanceToEdges = DistancesToEdge(connections);

        var lengthToEdge = connections.Keys
            .OrderByDescending(light => distanceToEdges[light])
            .First();

        return new Puzzle6Result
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
                .SelectMany(light => connections[light])
                .Where(seen.Add)
                .ToHashSet();
        }
    }

    /// <summary>
    /// TODO: part 2 rules.
    /// </summary>
    public static Puzzle6Result Part2(IReadOnlyDictionary<int, IReadOnlySet<int>> connections) => throw new NotImplementedException();
}

/// <summary>
/// Answer for one part, plus whatever context is useful in the UI's debug view and test failure messages.
/// </summary>
public record Puzzle6Result
{
    /// <summary>
    /// The puzzle answer.
    /// </summary>
    public required long Answer { get; init; }

    /// <summary>
    /// Each light's neighbours.
    /// </summary>
    public required IReadOnlyDictionary<int, IReadOnlySet<int>> Connections { get; init; }
    public Dictionary<int, int> DistanceToEdges { get; init; }

    public override string ToString() => JsonSerializer.Serialize(this);
}
