namespace AdventOfCode.Helpers;

using System.Diagnostics;
using System.Numerics;

/// <summary>
/// A rectangle at any rotation: a <see cref="Start"/> corner plus two perpendicular side vectors,
/// <see cref="Side"/> and <see cref="Across"/>. Set either:
/// <list type="bullet">
/// <item><see cref="End"/>, the opposite corner, for an upright rectangle (Side and Across follow the grid axes), or</item>
/// <item><see cref="Side"/> and <see cref="Across"/>, for any rotation (e.g. Side (2,1), Across (-1,2)).</item>
/// </list>
/// </summary>
[DebuggerDisplay("Start: ({Start.X},{Start.Y}) Side: ({Side.X},{Side.Y}) Across: ({Across.X},{Across.Y})")]
public record Rectangle<T>
    where T : unmanaged, INumber<T>
{
    private readonly Position<T>? end;
    private readonly Position<T>? side;
    private readonly Position<T>? across;

    public required Position<T> Start { get; init; }

    /// <summary>
    /// The corner opposite <see cref="Start"/>.
    /// </summary>
    public Position<T> End
    {
        get => end ?? Start + Side + Across;
        init => end = value;
    }

    /// <summary>
    /// First side, from <see cref="Start"/> to the next corner. Upright: along X.
    /// </summary>
    public Position<T> Side
    {
        get => side ?? new Position<T>(End.X - Start.X, T.Zero);
        init => side = value;
    }

    /// <summary>
    /// Second side, perpendicular to <see cref="Side"/>. Upright: along Y.
    /// </summary>
    public Position<T> Across
    {
        get => across ?? DefaultAcross();
        init => across = value;
    }

    /// <summary>
    /// The four corners, in order around the rectangle starting at <see cref="Start"/>.
    /// </summary>
    public IReadOnlyList<Position<T>> Corners => [Start, Start + Side, Start + Side + Across, Start + Across];

    /// <summary>
    /// Distance between the corners along X (0 for a vertical line).
    /// </summary>
    public T Width => T.Abs(End.X - Start.X);

    /// <summary>
    /// Distance between the corners along Y (0 for a horizontal line).
    /// </summary>
    public T Height => T.Abs(End.Y - Start.Y);

    /// <summary>
    /// Number of cells covered by an upright rectangle, counting both edges.
    /// </summary>
    public T Area => (Width + T.One) * (Height + T.One);

    /// <summary>
    /// True when the sides run along the grid rows and columns.
    /// </summary>
    public bool IsAxisAligned => Side.X == T.Zero || Side.Y == T.Zero;

    /// <summary>
    /// True when both sides are the same length (they are always perpendicular).
    /// </summary>
    public bool IsSquare => LengthSquared(Side) == LengthSquared(Across);

    /// <summary>
    /// <see cref="Across"/> when it wasn't set: the upright side implied by <see cref="End"/>.
    /// </summary>
    protected virtual Position<T> DefaultAcross() => new(T.Zero, End.Y - Start.Y);

    /// <summary>
    /// Same shape when the corner and both sides match, however the rectangle was built.
    /// </summary>
    public virtual bool Equals(Rectangle<T>? other)
    {
        return ReferenceEquals(this, other)
            || (other is { }
                && EqualityContract == other.EqualityContract
                && Start == other.Start
                && Side == other.Side
                && Across == other.Across);
    }

    public override int GetHashCode() => HashCode.Combine(EqualityContract, Start, Side, Across);

    private static T LengthSquared(Position<T> vector) => vector.X * vector.X + vector.Y * vector.Y;
}

/// <summary>
/// <see cref="Rectangle{T}"/> with <see cref="long"/> coordinates.
/// </summary>
public record Rectangle : Rectangle<long>;
