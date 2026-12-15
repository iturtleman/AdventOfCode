namespace AdventOfCode2026.Puzzle3;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public static class Puzzle03er
{
    public const char Corner = '#';

    /// <summary>
    /// Square grid of '#' and '.'; (0,0) is the top-left, X grows right, Y grows down.
    /// </summary>
    public static Grid<char> Parse(string input)
    {
        return new Grid<char>(input
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .SelectMany((line, y) => line.Select((value, x) => new GridData<char>
            {
                Position = new Position<int>(x, y),
                Value = value,
            })));
    }

    /// <summary>
    /// Count the squares: rectangles with '#' corners whose sides are equal.
    /// </summary>
    public static Puzzle03Result Part1(Grid<char> grid)
    {
        var squares = FindRectangles(grid).Where(r => r.IsSquare).ToList();
        return new(squares.Count, squares, grid.ToString());
    }

    /// <summary>
    /// Count the squares at any rotation whose four corners are '#'.
    /// </summary>
    public static Puzzle03Result Part2(Grid<char> grid)
    {
        var squares = FindSquares(grid).ToList();
        return new(squares.Count, squares, grid.ToString());
    }

    /// <summary>
    /// Every square, at any rotation, whose four corners are in-bounds '#'. Each pair of '#' gives a candidate first
    /// side; the <see cref="Square{T}"/> turns it clockwise to get the rest, and every corner must land on a '#'.
    /// Of a square's four clockwise sides exactly one points right or down-right (X &gt; 0, Y &gt;= 0), so keeping
    /// only those first sides returns each square once.
    /// </summary>
    public static IEnumerable<Square<int>> FindSquares(Grid<char> grid)
    {
        var corners = Corners(grid).ToList();
        return corners
            .SelectMany(start => corners
                .Select(next => next - start)
                .Where(side => side.X > 0 && side.Y >= 0)
                .Select(side => new Square<int> { Start = start, Side = side }))
            .Where(square => square.Corners.All(corner => IsCornerInBounds(grid, corner)));
    }

    private static bool IsCornerInBounds(Grid<char> grid, Position<int> position) =>
        grid.InBounds(position) && IsCorner(grid, position);

    /// <summary>
    /// Every rectangle whose four corners are '#', found by walking clockwise from each top-left corner:
    /// right along the row, down the column, left along the row, then up back to the start.
    /// Each rectangle is returned once, with <see cref="Rectangle{T}.Start"/> top-left and <see cref="Rectangle{T}.End"/> bottom-right.
    /// </summary>
    public static IEnumerable<Rectangle<int>> FindRectangles(Grid<char> grid)
    {
        return Corners(grid)
            .SelectMany(topLeft => CornersToward(grid, topLeft, Position<int>.Right)     // another '#' to the right
            .SelectMany(topRight => CornersToward(grid, topRight, Position<int>.Down))   // another '#' below
            .Where(bottomRight => CornersToward(grid, bottomRight, Position<int>.Left)   // another '#' to the left…
                .Any(bottomLeft => bottomLeft.X == topLeft.X))                          // …with the initial '#' above it
            .Select(bottomRight => new Rectangle<int>
            {
                Start = topLeft,
                End = bottomRight,
            }));
    }

    /// <summary>
    /// Every '#' in reading order (top row first, left to right).
    /// </summary>
    private static IEnumerable<Position<int>> Corners(Grid<char> grid) =>
        Enumerable.Range(0, grid.Rows * grid.Cols)
            .Select(i => new Position<int>(i % grid.Cols, i / grid.Cols))
            .Where(position => IsCorner(grid, position));

    /// <summary>
    /// Walk from <paramref name="origin"/> in steps of <paramref name="direction"/> (e.g. <see cref="Position{T}.Right"/>
    /// = (1,0), or a tilted (2,1)) until leaving the grid, returning every '#' landed on, nearest first.
    /// </summary>
    private static IEnumerable<Position<int>> CornersToward(Grid<char> grid, Position<int> origin, Position<int> direction)
    {
        return Enumerable.Range(1, Math.Max(grid.Rows, grid.Cols))
            .Select(steps => origin + new Position<int>(direction.X * steps, direction.Y * steps))
            .TakeWhile(grid.InBounds)
            .Where(position => IsCorner(grid, position));
    }

    private static bool IsCorner(Grid<char> grid, Position<int> position) => grid[position].Value == Corner;
}

/// <summary>
/// Answer for one part, plus whatever context is useful in the UI's debug view and test failure messages.
/// </summary>
/// <param name="Answer">number of squares found</param>
/// <param name="Squares">each square found (part 1: upright <see cref="Rectangle{T}"/>s that are square; part 2: <see cref="Square{T}"/>s at any rotation)</param>
/// <param name="Grid">the input grid</param>
public record Puzzle03Result(int Answer, IReadOnlyList<Rectangle<int>> Squares, string Grid)
{
    public override string ToString()
    {
        return JsonSerializer.Serialize(new
        {
            Answer,
            Squares = Squares.Select(square => string.Join(" ", square.Corners.Select(c => $"({c.X},{c.Y})"))),
            Grid,
        });
    }
}
