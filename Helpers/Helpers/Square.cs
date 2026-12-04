namespace AdventOfCode.Helpers;

using System.Numerics;

/// <summary>
/// A <see cref="Rectangle{T}"/> with equal sides, at any rotation. Set <see cref="Rectangle{T}.Start"/> and
/// <see cref="Rectangle{T}.Side"/>; <see cref="Rectangle{T}.Across"/> defaults to <c>Side.TurnClockwise()</c>, so the
/// corners run clockwise on screen (Y grows down). Only valid while <see cref="Rectangle{T}.IsSquare"/> is true,
/// i.e. don't set an <c>Across</c> or <c>End</c> that makes the sides unequal.
/// </summary>
public record Square<T> : Rectangle<T>
    where T : unmanaged, INumber<T>
{
    /// <summary>
    /// Position of bottom Righ when <see cref="Side"/> is Top Left
    /// </summary>
    protected override Position<T> DefaultAcross() => Side.TurnClockwise();
}
