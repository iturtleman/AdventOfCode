
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

namespace AdventOfCode2024;

public class WordSearch
{
    private readonly Grid<char> grid;

    public WordSearch(string input)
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

    public IEnumerable<XmasGridContext> GetWordCount(string TargetWord = "XMAS")
    {
        var startLetter = TargetWord.First();
        var xToStart = grid.Where(a => a.Value.Equals(startLetter))
            .Select(GridData =>
            {
                return new XmasGridContext
                {
                    WordSoFar = $"{startLetter}",
                    Current = GridData,
                    Visited = new HashSet<Position<int>> { GridData.Position, },
                    Start = GridData,
                };
            })
            .ToHashSet();
        var q = new Queue<XmasGridContext>(xToStart);
        while (q.Any())
        {
            var current = q.Dequeue();
            var directions = (current.Direction is null
                    ? Directions
                    : (IEnumerable<Position<int>>)[((Position<int>)current.Direction!)]);
            var options = directions
                .Distinct()
                .Select(d => current.Current.Position + d)
                .Where(a => Unvisited(current, a))
                .Where(InBoard)
                .Where(a =>
                {
                    bool retval = TargetWord[current.WordSoFar.Length].Equals(grid[a].Value);
                    return retval;
                })
                .Select(a => current with
                {
                    Current = grid[a],
                    Visited = current.Visited.Union([a]).ToHashSet(),
                    WordSoFar = $"{current.WordSoFar}{grid[a].Value}",
                    PrevPos = current.Current.Position,
                    Direction = current.Direction ?? (a - current.Start.Position),
                })
                .Where(a => a.WordSoFar.Length <= TargetWord.Length)
                .ToList();
            foreach (var x in options)
            {
                if (x.WordSoFar.Equals(TargetWord))
                {
                    XmasS.Add(x);
                }
                else
                {
                    q.Enqueue(x);
                }
                yield return x;
            }
        }
    }

    public IEnumerable<XmasGridContext> GetMasCount(char startLetter = 'A')
    {
        var aToStart = grid.Where(a => a.Value.Equals(startLetter))
            .Select(GridData =>
            {
                return new XmasGridContext
                {
                    WordSoFar = $"{startLetter}",
                    Current = GridData,
                    Visited = new HashSet<Position<int>> { GridData.Position, },
                    Start = GridData,
                };
            })
            .ToHashSet();

        var retval = aToStart.Where(MakesAnXMas).ToList();
        foreach (var item in retval)
        {
            XmasS.Add(item);
        }
        return retval;
    }

    private bool MakesAnXMas(XmasGridContext context)
    {
        return MakeXMasContext(context).Where(a => a.Equals("MAS") || a.Equals("SAM")).Count() == 2;
    }

    private IEnumerable<string> MakeXMasContext(XmasGridContext context)
    {
        return Directions2.Select(p => p + context.Current.Position)
            .Chunk(2)
            .Where(c => c.All(InBoard))
            .Select(p => $"{grid[p.First()].Value}{context.Current.Value}{grid[p.Last()].Value}");
    }

    private bool Unvisited(XmasGridContext ctx, Position<int> position)
    {
        return !ctx.Visited.Contains(position);
    }

    public bool InBoard(Position<int> data)
    {
        return grid.InBounds(data);
    }

    public sealed record XmasGridContext : IEquatable<XmasGridContext>
    {
        public required GridData<char> Current { get; init; }
        public required GridData<char> Start { get; init; }
        public required string WordSoFar { get; init; }
        public required HashSet<Position<int>> Visited { get; init; }
        public Position<int> PrevPos { get; init; }
        public Position<int>? Direction { get; init; }
    }

    public ISet<XmasGridContext> XmasS { get; } = new HashSet<XmasGridContext>();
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
}
