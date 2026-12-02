using System.Diagnostics;

namespace AdventOfCode2024;

[DebuggerDisplay("({Position.X},{Position.Y}) {Value?.ToString()}")]
public record GridData<T>
{
    public required Position<int> Position { get; init; }
    public required T Value { get; set; }
}