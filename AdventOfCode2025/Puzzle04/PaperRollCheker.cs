
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

namespace AdventOfCode2026;

public class PaperRollCheker
{
    private const char RemovedRollChar = 'x';
    private const char RollChar = '@';
    private readonly Grid<char> grid;

    public PaperRollCheker(string input)
    {
        grid = new Grid<char>(input
            .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .SelectMany((line, y) => line.Select((a, x) =>
                new GridData<char>
                {
                    Position = new Position<int>(x, y),
                    Value = a
                })));
    }

    public IEnumerable<GridData<char>> Where(Func<GridData<char>, bool> predicate)
    {
        return grid.Where(predicate);
    }
    public IEnumerable<T> Select<T>(Func<GridData<char>, T> predicate)
    {
        return grid.Select(predicate);
    }

    /// <summary>
    /// returns number of rolls removed when all possible were removed
    /// </summary>
    public IEnumerable<MovableRollContext> RepeatedlyUnblockRolls()
    {
        var numRemoved = -1;
        while (numRemoved != 0)
        {
            var removable = GetUnblockedRolls();
            numRemoved = removable.Count();
            foreach (var roll in removable)
            {
                grid[roll.Current.Position].Value = RemovedRollChar;
                yield return roll;
            }
        }
        TotalRollsRemoved = grid.Where(x => x.Value.Equals(RemovedRollChar)).Count();
    }

    public IEnumerable<MovableRollContext> GetUnblockedRolls(char rollSymbol = RollChar, int numRollsNearThatBlockAccess = 4)
    {
        var rolls = grid
            .Where(a => a.Value == rollSymbol)
            .Select(GridData =>
            {
                return new MovableRollContext
                {
                    CountRollsNearbly = 0,
                    Current = GridData,
                    Visited = new HashSet<Position<int>> { GridData.Position, },
                    Start = GridData,
                };
            })
            .ToHashSet();

        var q = new Queue<MovableRollContext>(rolls);
        while (q.Any())
        {
            var current = q.Dequeue();
            var directions = Directions;
            var surroundingRolls = directions
                .Distinct()
                .Select(d => current.Current.Position + d)
                .Where(a => Unvisited(current, a))
                .Where(InBoard)
                .Where(a => grid[a].Value == rollSymbol)
                .ToList();
            if (surroundingRolls.Count < 4)
            {
                yield return current with
                {
                    CountRollsNearbly = current.CountRollsNearbly + surroundingRolls.Count,
                    PrevPos = current.Current.Position,
                };
            }
        }
    }

    private bool Unvisited(MovableRollContext ctx, Position<int> position)
    {
        return !ctx.Visited.Contains(position);
    }

    public bool InBoard(Position<int> data)
    {
        return grid.InBounds(data);
    }

    public sealed record MovableRollContext : IEquatable<MovableRollContext>
    {
        public required GridData<char> Current { get; init; }
        public required GridData<char> Start { get; init; }
        public required long CountRollsNearbly { get; init; }
        public required HashSet<Position<int>> Visited { get; init; }
        public Position<int> PrevPos { get; init; }
    }

    public int TotalRollsRemoved { get; private set; }
    public ISet<MovableRollContext> XmasS { get; } = new HashSet<MovableRollContext>();
    public int Columns => grid.Cols;
    public IReadOnlyCollection<Position<int>> Directions { get; } = new[]
    {
        new Position<int>( 1,  0),
        new Position<int>( 0,  1),
        new Position<int>(-1,  0),
        new Position<int>( 0, -1),

        new Position<int>( 1,  1),
        new Position<int>(-1, -1),

        new Position<int>( -1, 1),
        new Position<int>( 1, -1),
    }.ToHashSet();

    public IReadOnlyCollection<Position<int>> Directions2 { get; } = new[]
    {
        new Position<int>( 1,  1),
        new Position<int>(-1, -1),

        new Position<int>( -1, 1),
        new Position<int>( 1, -1),
    }.ToHashSet();

    public override string ToString()
    {
        return grid.ToString();
    }
}
