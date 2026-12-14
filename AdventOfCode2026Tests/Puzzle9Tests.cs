namespace AdventOfCode2026.Tests.Puzzles;

using System.Text;
using AdventOfCode.Helpers;
using AdventOfCode2026.Puzzle9;
using UI.Components.Layout;
using UI.Components.Pages.Year2026;

[TestClass]
public class Puzzle9Tests
{
    /// <summary>
    /// The example board once every damaged trace is repaired.
    /// </summary>
    private const string RepairedExample = """
        F-7#F7
        L.....
        F..JF.
        L..7..
        F.....
        L-J#LJ
        """;

    [TestMethod]
    [Timeout(30 * 1000)]
    public async Task TestParseExample()
    {
        var grid = Puzzle9er.Parse(await ReadInput("puzzle09_1Exampleinput"));

        Assert.AreEqual(36, grid.Count);
        Assert.AreEqual(Puzzle9er.Obstruction, grid[new Position<int>(3, 0)].Value);
        Assert.AreEqual('F', grid[new Position<int>(0, 2)].Value);
        Assert.AreEqual('7', grid[new Position<int>(3, 3)].Value);
        Assert.AreEqual(Puzzle9er.Damaged, grid[new Position<int>(5, 5)].Value);
    }

    /// <summary>
    /// The repaired example keeps every trace the damaged one already had, and fills only damaged tiles.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    public async Task TestRepairedExampleKeepsGivenTraces()
    {
        var damaged = Puzzle9er.Parse(await ReadInput("puzzle09_1Exampleinput"));
        var repaired = Puzzle9er.Parse(RepairedExample);

        var changed = damaged
            .Where(tile => tile.Value != repaired[tile.Position].Value)
            .ToList();

        Assert.IsTrue(changed.All(tile => tile.Value == Puzzle9er.Damaged), string.Join(", ", changed));
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle09_1Exampleinput", 0L)]
    //[DataRow("puzzle09input", )]
    public async Task Part1(string input, long expected)
    {
        var p = new Puzzle { InputFile = input, Input = await ReadInput(input) };

        new Puzzle09().OnClickPart1(p).ToList();

        Assert.AreEqual(expected, p.Result1, p.DebugInfo1?.ToString());
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle09_1Exampleinput", 0L)]
    //[DataRow("puzzle09input", )]
    public async Task Part2(string input, long expected)
    {
        var p = new Puzzle { InputFile = input, Input = await ReadInput(input) };

        new Puzzle09().OnClickPart2(p).ToList();

        Assert.AreEqual(expected, p.Result2, p.DebugInfo2?.ToString());
    }

    private async Task<string> ReadInput(string input)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        return await streamReader.ReadToEndAsync();
    }
}
