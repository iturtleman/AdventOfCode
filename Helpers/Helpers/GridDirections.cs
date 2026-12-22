namespace AdventOfCode.Helpers;

using System;
using System.Collections.Generic;

/// <summary>
/// The four ways to step between neighbouring grid tiles, on a grid where (0,0) is the top-left and Y grows down.
/// <see cref="GridDirectionsExtensions.ToPosition"/> gives each one's step as a <see cref="Position{T}"/>.
/// </summary>
public enum GridDirections
{
    Up,
    Down,
    Left,
    Right,
}

public static class GridDirectionsExtensions
{
    /// <summary>
    /// Every direction, in declaration order, so <c>(int)direction</c> is its index here.
    /// </summary>
    public static readonly IReadOnlyList<GridDirections> All = Enum.GetValues<GridDirections>();

    /// <summary>
    /// The step each direction takes. Y grows down, so <see cref="GridDirections.Up"/> is (0, −1).
    /// </summary>
    public static readonly IReadOnlyDictionary<GridDirections, Position<int>> Offsets =
        new Dictionary<GridDirections, Position<int>>
        {
            [GridDirections.Up] = new(0, -1),
            [GridDirections.Down] = new(0, 1),
            [GridDirections.Left] = new(-1, 0),
            [GridDirections.Right] = new(1, 0),
        };

    public static Position<int> ToPosition(this GridDirections direction) => Offsets[direction];

    /// <summary>
    /// The way back: up ↔ down, left ↔ right.
    /// </summary>
    public static GridDirections Opposite(this GridDirections direction)
    {
        return direction switch
        {
            GridDirections.Up => GridDirections.Down,
            GridDirections.Down => GridDirections.Up,
            GridDirections.Left => GridDirections.Right,
            GridDirections.Right => GridDirections.Left,
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null),
        };
    }
}
