namespace AdventOfCode2026;

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Microsoft.Z3;

public class Puzzle11er
{
    public Dictionary<(string start, string end), long> Memo = [];
    private DevicePathNode EndDevice = new() { Source = "out", Targets = [], };

    public Dictionary<string, DevicePathNode> Devices { get; }
    public Puzzle11er(string input)
    {
        var lines = input.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        Devices = lines.Select(DevicePathNode.Parse)
            .GroupBy(a => a.Source)
            .ToDictionary(grp => grp.Key, grp => grp.Select(a => a).Single(), StringComparer.InvariantCultureIgnoreCase);
    }

    public long GetPathsFromSourceToTarget(string start, string end)
    {
        if (Memo.TryGetValue((start, end), out var cached))
        {
            return cached;
        }

        if (start == end)
        {
            return Memo[(start, end)] = 1L;
        }

        return Memo[(start, end)] = Devices.TryGetValue(start, out var d)
            ? d.Targets.Sum(adjacent => GetPathsFromSourceToTarget(adjacent, end))
            : 0;
    }
}

public record DevicePathNode
{
    public required string Source { get; init; }
    public required HashSet<string> Targets { get; init; }

    public static DevicePathNode Parse(string line)
    {
        var splitty = line.Split([':', ' '], StringSplitOptions.RemoveEmptyEntries);
        return new DevicePathNode
        {
            Source = splitty[0],
            Targets = [.. splitty[1..]],
        };
    }
}
public record PathFromSourceToTarget
{
    public int TimesHit { get; set; }
    public required DevicePathNode Source { get; init; }
    public required IReadOnlyList<IReadOnlyList<DevicePathNode>> Paths { get; init; }
    public override string ToString()
    {
        return $"{TimesHit}|{string.Join('|', Paths.Select(p => string.Join("=>", p.Select(d => d.Source))))}";
    }
}