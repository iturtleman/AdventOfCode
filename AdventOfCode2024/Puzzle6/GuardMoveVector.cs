namespace AdventOfCode2024;

public record GuardMoveVector(GuardMapper.GuardFacing Direction, Position<int> Position)
{
    public static implicit operator (GuardMapper.GuardFacing dir, Position<int> Position)(GuardMoveVector value)
    {
        return (value.Direction, value.Position);
    }

    public static implicit operator GuardMoveVector((GuardMapper.GuardFacing dir, Position<int> Position) value)
    {
        return new GuardMoveVector(value.dir, value.Position);
    }
}