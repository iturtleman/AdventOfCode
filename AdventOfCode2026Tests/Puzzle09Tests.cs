namespace AdventOfCode2026.Tests.Puzzles;

using System.Text;
using AdventOfCode.Helpers;
using AdventOfCode2026.Puzzle9;
using UI.Components.Layout;
using UI.Components.Pages.Year2026;

[TestClass]
public class Puzzle09Tests
{
    /// <summary>
    /// How long each repaired board takes to print: example 1 repaired, a single loop around one obstruction, and
    /// example 2 repaired.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("""
        F-7#F7
        L.....
        F..JF.
        L..7..
        F.....
        L-J#LJ
        """, 290521L)]
    [DataRow("""
        F-7
        |#|
        L-J
        """, 50104L)]
    [DataRow("""
        F7F-.....7
        |||F..|L..
        ..||FJL-..
        ...LJF-..J
        L..7#L..-7
        F..JF-.F7|
        |F7#L..|||
        |||F...JLJ
        ||||..---7
        LJLJL----J
        """, 1853455L)]
    public void TestPrintTime(string board, long expected)
    {
        Assert.AreEqual(expected, Puzzle09er.PrintTime(Puzzle09er.Parse(board)));
    }

    /// <summary>
    /// Repairing an example fills in exactly the traces that can be deduced.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle09_1Exampleinput", """
        F-7#F7
        L.....
        F..JF.
        L..7..
        F.....
        L-J#LJ
        """)]
    [DataRow("puzzle09_2Exampleinput", """
        F7F-.....7
        |||F..|L..
        ..||FJL-..
        ...LJF-..J
        L..7#L..-7
        F..JF-.F7|
        |F7#L..|||
        |||F...JLJ
        ||||..---7
        LJLJL----J
        """)]
    public async Task TestRepairExample(string input, string expected)
    {
        var repaired = Puzzle09er.Repair(Puzzle09er.Parse(await ReadInput(input)));

        Assert.AreEqual(Puzzle09er.Parse(expected).ToString(), repaired.ToString());
    }

    /// <summary>
    /// Solving an example gives every tile a shape, with all the traces in one circuit.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle09_1Exampleinput", """
        F-7#F7
        L7|FJ|
        FJLJFJ
        L7F7L7
        FJ|L7|
        L-J#LJ
        """)]
    [DataRow("puzzle09_2Exampleinput", """
        F7F-7F7F-7
        |||FJ||L7|
        ||||FJL-J|
        |LJLJF---J
        L--7#L---7
        F--JF-7F7|
        |F7#L7||||
        |||F7|LJLJ
        |||||L---7
        LJLJL----J
        """)]
    public async Task TestSolveCircuitExample(string input, string expected)
    {
        var solved = Puzzle09Circuit.Solve(Puzzle09er.Parse(await ReadInput(input)));

        Assert.AreEqual(Puzzle09er.Parse(expected).ToString(), solved?.ToString());
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    public async Task TestParseExample()
    {
        var grid = Puzzle09er.Parse(await ReadInput("puzzle09_1Exampleinput"));

        Assert.AreEqual(36, grid.Count);
        Assert.AreEqual(Puzzle09er.Obstruction, grid[new Position<int>(3, 0)].Value);
        Assert.AreEqual('F', grid[new Position<int>(0, 2)].Value);
        Assert.AreEqual('7', grid[new Position<int>(3, 3)].Value);
        Assert.AreEqual(Puzzle09er.Damaged, grid[new Position<int>(5, 5)].Value);
    }

    /// <summary>
    /// A repaired example keeps every trace the damaged one already had, and changes only damaged tiles.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle09_1Exampleinput", """
        F-7#F7
        L.....
        F..JF.
        L..7..
        F.....
        L-J#LJ
        """)]
    [DataRow("puzzle09_2Exampleinput", """
        F7F-.....7
        |||F..|L..
        ..||FJL-..
        ...LJF-..J
        L..7#L..-7
        F..JF-.F7|
        |F7#L..|||
        |||F...JLJ
        ||||..---7
        LJLJL----J
        """)]
    public async Task TestRepairedExampleKeepsGivenTraces(string input, string repairedBoard)
    {
        var damaged = Puzzle09er.Parse(await ReadInput(input));
        var repaired = Puzzle09er.Parse(repairedBoard);

        var changed = damaged
            .Where(tile => tile.Value != repaired[tile.Position].Value)
            .ToList();

        Assert.IsTrue(changed.All(tile => tile.Value == Puzzle09er.Damaged), string.Join(", ", changed));
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle09_1Exampleinput", 290521L)]
    [DataRow("puzzle09_2Exampleinput", 1853455L)]
    [DataRow("puzzle09input", 7949369805L)]
    public async Task Part1(string input, long expected)
    {
        var p = new Puzzle { InputFile = input, Input = await ReadInput(input) };

        new Puzzle09().OnClickPart1(p).ToList();

        Assert.AreEqual(expected, p.Result1, p.DebugInfo1?.ToString());
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle09_1Exampleinput", 662985L)]
    [DataRow("puzzle09_2Exampleinput", 2663193L)]
    [DataRow("puzzle09input", 8699156735L)]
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
