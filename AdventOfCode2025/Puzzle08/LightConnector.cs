namespace AdventOfCode2026;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

public class LightConnector
{
    public LightConnector(string input)
    {
        this.JunctionBoxen = input.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Split([',']))
            .Select(boxPos => new JunctionBox
            {
                Position = new Position<long>(long.Parse(boxPos[0]), long.Parse(boxPos[1]), long.Parse(boxPos[2])),
            })
            .ToList();
    }

    public List<JunctionBox> JunctionBoxen { get; }
    public List<HashSet<JunctionBox>> Circuits { get; } = [];

    public IEnumerable<List<HashSet<JunctionBox>>> JoinThem(Func<List<JunctionBox>, List<HashSet<JunctionBox>>, JunctionBox, JunctionBox, bool> breakCondition)
    {
        var distances = GetDistances(JunctionBoxen);
        while (distances.Count > 0)
        {
            var (curr, bestConnection) = distances.Dequeue();

            var circuitI1 = Circuits.FirstOrDefault(c => c.Contains(curr));
            var circuitI2 = Circuits.FirstOrDefault(c => c.Contains(bestConnection));

            if (circuitI1 is not null && circuitI2 is not null)
            {
                if (circuitI1 != circuitI2)
                {
                    // merge i1 circuit into i2 circuit
                    circuitI1.UnionWith(circuitI2);
                    Circuits.Remove(circuitI2);
                }
            }
            else if (circuitI1 is not null) { circuitI1.Add(bestConnection); }
            else if (circuitI2 is not null) { circuitI2.Add(curr); }
            else { Circuits.Add([curr, bestConnection]); }
            yield return Circuits;
            if (breakCondition(JunctionBoxen, Circuits, curr, bestConnection))
            {
                break;
            }
        }
    }

    private PriorityQueue<(JunctionBox, JunctionBox), long> GetDistances(List<JunctionBox> junctionBoxen)
    {
        PriorityQueue<(JunctionBox, JunctionBox), long> distances = new();
        for (var i = 0; i < junctionBoxen.Count; i++)
            for (var j = i + 1; j < junctionBoxen.Count; j++)
                distances.Enqueue((junctionBoxen[i], junctionBoxen[j]), junctionBoxen[i].Position.DistanceSquared(junctionBoxen[j].Position));
        return distances;
    }
}

[DebuggerDisplay("({Position.X},{Position.Y}, {Position.Z})")]
public record JunctionBox
{
    public required Position<long> Position { get; init; }
}