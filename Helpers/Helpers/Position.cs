namespace AdventOfCode.Helpers;

using System.Diagnostics;
using System.Globalization;
using System.Numerics;

[DebuggerDisplay("({X},{Y}, {Z})")]
public record struct Position<T>(T X, T Y, T Z = default)
    : IComparable<Position<T>>
    where T : unmanaged, INumber<T>
{
    public static Position<T> Down { get; internal set; } = new Position<T>(T.Zero, T.One);
    public static Position<T> Up { get; internal set; } = new Position<T>(T.Zero, -T.One);
    public static Position<T> Left { get; internal set; } = new Position<T>(-T.One, T.Zero);
    public static Position<T> Right { get; internal set; } = new Position<T>(T.One, T.Zero);

    /// <summary>
    /// Order by X, then Y, then Z.
    /// </summary>
    public int CompareTo(Position<T> other)
    {
        return X.Equals(other.X)
            ? Y.Equals(other.Y)
                ? Z.CompareTo(other.Z)
                : Y.CompareTo(other.Y)
            : X.CompareTo(other.X);
    }

    /// <summary>
    /// This position read as a direction, turned 90° clockwise on screen (Y grows down):
    /// <see cref="Right"/> (1,0) → <see cref="Down"/> (0,1) → <see cref="Left"/> (-1,0) → <see cref="Up"/> (0,-1).
    /// Works for any direction, e.g. (2,1) → (-1,2).
    /// </summary>
    public Position<T> TurnClockwise() => new(-Y, X, Z);


    /// <summary>
    /// Parse `x,y` or `x,y,z`; each part may be signed (`+17,-161`) and padded with spaces.
    /// </summary>
    public static Position<T> Parse(string s)
    {
        var parts = s
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(part => T.Parse(part.Trim(), CultureInfo.InvariantCulture))
            .ToArray();

        return parts switch
        {
            [var x, var y] => new Position<T>(x, y),
            [var x, var y, var z] => new Position<T>(x, y, z),
            _ => throw new FormatException($"Expected x,y or x,y,z but got '{s}'."),
        };
    }

    public T DistanceSquared(Position<T> other)
    {
        var dx = other.X - X;
        var dy = other.Y - Y;
        var dz = other.Z - Z;
        return dx * dx + dy * dy + dz * dz;
    }

    object ToDump()
    {
        return new { X, Y, Z };
    }

    public static Position<T> operator +(Position<T> pos, Position<T> direction)
    {
        return new Position<T>
        {
            X = pos.X + direction.X,
            Y = pos.Y + direction.Y,
            Z = pos.Z + direction.Z,
        };
    }
    public static Position<T> operator -(Position<T> final, Position<T> initial)
    {
        return new Position<T>
        {
            X = final.X - initial.X,
            Y = final.Y - initial.Y,
            Z = final.Z - initial.Z,
        };
    }

    /// <summary>
    /// This position read as a direction, reversed. A method, not a property: a record prints every property in
    /// ToString(), and a Position-typed property would print its own Opposite forever (stack overflow).
    /// </summary>
    public readonly Position<T> Opposite() => new(-X, -Y, -Z);
}

public interface IAdditionSubtraction<T> where T : IAdditionSubtraction<T>
{
    static abstract IAdditionSubtraction<T> operator +(
        IAdditionSubtraction<T> left,
        IAdditionSubtraction<T> right);

    static abstract IAdditionSubtraction<T> operator -(
        IAdditionSubtraction<T> left,
        IAdditionSubtraction<T> right);
}