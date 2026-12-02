namespace AdventOfCode.Helpers;

using System.Diagnostics;
using System.Numerics;

[DebuggerDisplay("({Position.X},{Position.Y}) {Value?.ToString()}")]
public record GridData<TPos, T>
    where TPos : unmanaged, INumber<TPos>
{
    public required Position<TPos> Position { get; init; }
    public required T Value { get; set; }
}


[DebuggerDisplay("({Position.X},{Position.Y}) {Value?.ToString()}")]
public record GridData<T> : GridData<int, T>
{
}