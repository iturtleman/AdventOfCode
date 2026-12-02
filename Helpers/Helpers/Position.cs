namespace AdventOfCode.Helpers;

using System.Diagnostics;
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

    public int CompareTo(Position<T> other)
    {
        if (other.X.Equals(X))
            if (other.Y.Equals(Y))
                if (other.Z.Equals(Z))
                    return 0;
                else
                    return Z.CompareTo(other.Z);
            else
                return Y.CompareTo(other.Y);
        else
            return X.CompareTo(other.X);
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