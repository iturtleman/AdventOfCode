namespace AdventOfCode2025;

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
using VisitedValueType = Dictionary<TachyonMoveVector, int>;

public class TachyonBeamer
{
    public const char VisitedMarker = '|';
    public const char Splitter = '^';
    public const char StartPos = 'S';
    public const char Space = '.';

    public HashSet<TachyonMoveVector> Splits { get; } = [];

    public Func<bool> Debug { get; set; } = () => false;

    public static IReadOnlyDictionary<Facings, Position<int>> Directions = new Dictionary<Facings, Position<int>>
    {
        { Facings.Up, new Position<int>(0,-1) },
        { Facings.Right, new Position<int>(1,0)  },
        { Facings.Down, new Position<int>(0,1)  },
        { Facings.Left, new Position<int>(-1,0) },
    };
    public TachyonBeamer(string input)
    {
        Grid = new Grid<char>(input
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .SelectMany((line, y) =>
                line.Select((a, x) =>
                    new GridData<char>
                    {
                        Position = new Position<int>(x, y),
                        Value = a,
                    }
                )
            )
        );
    }
    public Grid<char> Grid { get; }

    public IEnumerable<object> Part1()
    {
        var grid = new Grid<char>(this.Grid.Select(a => a with { }).ToList());

        ConcurrentDictionary<Position<int>, VisitedValueType> visited = new();
        foreach (var step in WalkGridPart1(grid, visited, Splits))
        {
            yield return step;
        }
    }

    public IEnumerable<object> WalkGridPart1(
        Grid<char> grid,
        ConcurrentDictionary<Position<int>, VisitedValueType> visited,
        HashSet<TachyonMoveVector> blockSpots)
    {
        var q = new Queue<TachyonMoveVector>([..grid
            .Where(a => a.Value.Equals(StartPos))
            .Select(a=>new TachyonMoveVector(Facings.Down, a.Position))]);

        while (q.Count > 0)
        {
            var curr = q.Dequeue();

            // walk until not space
            while (grid.InBounds(curr.Position + Directions[curr.Direction]))
            {
                // walk it out
                curr = curr with { Position = curr.Position + Directions[curr.Direction] };
                var marked = MarkVisited(grid, curr);
                if (!marked)
                {
                    if (grid[curr.Position].Value.Equals(Splitter))
                    {
                        Splits.Add(curr);
                        foreach (var spawnPos in new[] { Facings.Left, Facings.Right }.Select(dir => Directions[dir]))
                        {
                            var potentialNew = curr with { Position = curr.Position + spawnPos, };
                            var newMarked = MarkVisited(grid, potentialNew);
                            if (newMarked)
                            {
                                q.Enqueue(potentialNew);
                            }
                        }
                    }
                    yield return grid.ToString();
                    break;
                }
            }
            MarkVisited(grid, curr);
            yield return grid.ToString();
        }
    }
    public long Part2()
    {
        var grid = new Grid<char>(this.Grid.Select(a => a with { }).ToList());

        var start = grid
            .Where(a => a.Value.Equals(StartPos))
            .Single()
            .Position + Position<int>.Down;
        return CountTimelines(grid, start, []);
    }

    public long CountTimelines(
        Grid<char> grid,
        Position<int> pos,
        Dictionary<Position<int>, long> memo)
    {
        if (memo.TryGetValue(pos, out var cached))
        {
            return cached;
        }

        var below = pos + Position<int>.Down;
        if (!grid.InBounds(below))
        {
            memo[pos] = 1L;
            return memo[pos];
        }

        switch (grid[below].Value)
        {
            case '.':
                memo[pos] = CountTimelines(grid, below, memo);
                return memo[pos];
            case '^':
                memo[pos] =
                    CountTimelines(grid, below + Position<int>.Left, memo)
                    + CountTimelines(grid, below + Position<int>.Right, memo);
                return memo[pos];
        }
        throw new Exception("Inconceivable");
    }

    private static bool MarkVisited(Grid<char> grid, TachyonMoveVector curr, bool part2 = false)
    {
        if (grid.InBounds(curr.Position))
        {
            if (grid[curr.Position].Value.Equals(Space))
            {
                grid[curr.Position].Value = VisitedMarker;
                return true;
            }
        }
        return false;
    }
}


public record TachyonMoveVector(Facings Direction, Position<int> Position)
{
    public static implicit operator (Facings dir, Position<int> Position)(TachyonMoveVector value)
    {
        return (value.Direction, value.Position);
    }

    public static implicit operator TachyonMoveVector((Facings dir, Position<int> Position) value)
    {
        return new TachyonMoveVector(value.dir, value.Position);
    }
}

public record QuantumTachyonManifold
{
    public required Grid<char> Grid { get; init; }
    public required TachyonMoveVector Pos { get; init; }
}

public enum Facings
{
    Up = 0,
    Right,
    Down,
    Left,
}