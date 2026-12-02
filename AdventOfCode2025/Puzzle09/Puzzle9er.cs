
namespace AdventOfCode2026;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

public class Puzzle9er
{
    public const char RedTile = '#';
    public const char Space = '.';
    private readonly Rectangle[] verticalEdges;
    private readonly Rectangle[] horizontalEdges;

    public Puzzle9er(string input)
    {
        var lines = input.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        var redTiles = InitializeGridData(lines);

        this.Grid = new Grid<long, char>(redTiles);

        var redPos = redTiles
            .Select(a => a.Position)
            .ToList();

        verticalEdges = Enumerable.Range(0, Grid.Count)
            /* same x for verts */
            .Where(i => redPos[i].X == redPos[(i + 1) % Grid.Count].X)
            .Select(i =>
            {
                var curr = redPos[i];
                var next = redPos[(i + 1) % redPos.Count];
                return new Rectangle
                {
                    Start = new Position<long>(
                        curr.X,
                        Math.Min(curr.Y, next.Y)),
                    End = new Position<long>(
                        curr.X,
                        Math.Max(curr.Y, next.Y)),
                };
            }).ToArray();

        horizontalEdges = Enumerable.Range(0, Grid.Count)
            /* same y for horiz */
            .Where(i => redPos[i].Y == redPos[(i + 1) % Grid.Count].Y)
            .Select(i =>
            {
                var curr = redPos[i];
                var next = redPos[(i + 1) % redPos.Count];
                return new Rectangle
                {
                    Start = new Position<long>(
                        Math.Min(curr.X, next.X),
                        curr.Y),
                    End = new Position<long>(
                        Math.Max(curr.X, next.X),
                        curr.Y),
                };
            }).ToArray();

        var reds = lines.Select(line => line.Split(',')).Select(parts => (x: long.Parse(parts[0]), y: long.Parse(parts[1]))).ToArray();
        var vertex_count = reds.Length;
        var vertical_edges = Enumerable.Range(0, vertex_count).Where(i => reds[i].x == reds[(i + 1) % vertex_count].x)
            .Select(i =>
                (x: reds[i].x,
                y1: Math.Min(reds[i].y, reds[(i + 1) % vertex_count].y),
                y2: Math.Max(reds[i].y, reds[(i + 1) % vertex_count].y)))
            .Select(prev => new Rectangle
            {
                Start = new Position<long>(
                        prev.x,
                        prev.y1),
                End = new Position<long>(
                        prev.x,
                        prev.y2),
            }).ToArray();
        var horizontal_edges = Enumerable.Range(0, vertex_count).Where(i => reds[i].y == reds[(i + 1) % vertex_count].y)
            .Select(i => (y: reds[i].y, x1: Math.Min(reds[i].x, reds[(i + 1) % vertex_count].x), x2: Math.Max(reds[i].x, reds[(i + 1) % vertex_count].x))).ToArray();


        MinX = this.Grid.Values.Min(a => a.Position.X);
        MaxX = this.Grid.Values.Max(a => a.Position.X);
        MinY = this.Grid.Values.Min(a => a.Position.Y);
        MaxY = this.Grid.Values.Max(a => a.Position.Y);

    }

    public Grid<long, char> Grid { get; }
    public long MinX { get; }
    public long MaxX { get; }
    public long MinY { get; }
    public long MaxY { get; }

    private IReadOnlyList<GridData<long, char>> InitializeGridData(string[] lines)
    {
        return lines
            .Select(line => line.Split(','))
            .Select(splitty => new Position<long>(long.Parse(splitty[0]), long.Parse(splitty[1])))
            .Select(pt => new GridData<long, char>
            {
                Position = pt,
                Value = RedTile,
            })
            .ToList();
    }

    public IEnumerable<Rectangle> FindPossibleRectangles(Predicate<Rectangle>? predicate = null)
    {
        var res = 0L;
        var vals = Grid.Where(a => a.Value.Equals(RedTile)).ToList();
        for (var i = 0; i < vals.Count; i++)
        {
            var a = vals[i];
            for (var j = i + 1; j < vals.Count; j++)
            {
                if (i == j) continue;
                var b = vals[j];
                var rec = new Rectangle
                {
                    End = b.Position,
                    Start = a.Position,
                };
                var area = rec.Area;
                if (area > res && (predicate?.Invoke(rec) ?? true))
                {
                    res = area;
                    yield return rec;
                }
            }
        }
    }
    public bool RectangleInPolygon(Rectangle r)
    {
        var rec = new Rectangle
        {
            Start = new(Math.Min(r.Start.X, r.End.X), Math.Min(r.Start.Y, r.End.Y)),
            End = new(Math.Max(r.Start.X, r.End.X), Math.Max(r.Start.Y, r.End.Y))
        };
        var retval = InsidePolygon((rec.Start.X, rec.Start.Y))
            && InsidePolygon((rec.Start.X, rec.End.Y))
            && InsidePolygon((rec.End.X, rec.Start.Y))
            && InsidePolygon((rec.End.X, rec.End.Y))
            && !VerticalEdgeCrosses(rec.Start.X, rec.End.X, rec.Start.Y)
            && !VerticalEdgeCrosses(rec.Start.X, rec.End.X, rec.End.Y)
            && !HorizontalEdgeCrosses(rec.Start.Y, rec.End.Y, rec.Start.X)
            && !HorizontalEdgeCrosses(rec.Start.Y, rec.End.Y, rec.End.X);
        return retval;
    }

    public bool InsidePolygon((long X, long Y) point) =>
        OnEdge(point)
        || verticalEdges.Count(e =>
            ((e.Start.Y > point.Y) != (e.End.Y > point.Y))
            && point.X < e.Start.X) % 2 == 1;
    public bool OnEdge((long X, long Y) point) =>
           horizontalEdges.Any(e =>
               e.Start.Y == point.Y
               && point.X >= e.Start.X
               && point.X <= e.End.X)
           || verticalEdges.Any(e =>
               e.Start.X == point.X
               && point.Y >= e.Start.Y
               && point.Y <= e.End.Y);
    public bool VerticalEdgeCrosses(long minX, long maxX, long y) =>
        verticalEdges.Any(e =>
               e.Start.X > minX
            && e.Start.X < maxX
            && y > e.Start.Y
            && y < e.End.Y);
    public bool HorizontalEdgeCrosses(long minY, long maxY, long x) =>
        horizontalEdges.Any(e =>
               e.End.Y > minY
            && e.End.Y < maxY
            && x > e.Start.X
            && x < e.End.X);
}

[DebuggerDisplay("X: [{Start.X}..{End.X}] Y:[{Start.Y}..{End.Y}]")]
public record Rectangle
{
    public required Position<long> Start { get; init; }
    public required Position<long> End { get; init; }

    public long Area
    {
        get
        {
            var diff = End - Start;
            return (Math.Abs(End.X - Start.X) + 1L) * (Math.Abs(End.Y - Start.Y) + 1L);
        }
    }
}