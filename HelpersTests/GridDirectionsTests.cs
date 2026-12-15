namespace AdventOfCode2026.Tests.Helpers;

using AdventOfCode.Helpers;

[TestClass]
public class GridDirectionsTests
{
    /// <summary>
    /// Each direction steps one tile, with Y growing down.
    /// </summary>
    [TestMethod]
    [DataRow(GridDirections.Up, 0, -1)]
    [DataRow(GridDirections.Down, 0, 1)]
    [DataRow(GridDirections.Left, -1, 0)]
    [DataRow(GridDirections.Right, 1, 0)]
    public void TestToPosition(GridDirections direction, int x, int y)
    {
        Assert.AreEqual(new Position<int>(x, y), direction.ToPosition());
    }

    /// <summary>
    /// The opposite direction steps straight back.
    /// </summary>
    [TestMethod]
    [DataRow(GridDirections.Up, GridDirections.Down)]
    [DataRow(GridDirections.Down, GridDirections.Up)]
    [DataRow(GridDirections.Left, GridDirections.Right)]
    [DataRow(GridDirections.Right, GridDirections.Left)]
    public void TestOpposite(GridDirections direction, GridDirections expected)
    {
        Assert.AreEqual(expected, direction.Opposite());
        Assert.AreEqual(direction.ToPosition().Opposite(), direction.Opposite().ToPosition());
    }
}
