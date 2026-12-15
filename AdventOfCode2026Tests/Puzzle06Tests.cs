namespace AdventOfCode2026.Tests.Puzzles;

using System.Text;
using AdventOfCode.Helpers;
using AdventOfCode2026.Puzzle6;
using UI.Components.Layout;
using UI.Components.Pages.Year2026;

[TestClass]
public class Puzzle06Tests
{
    /// <summary>
    /// Every connection in the example is bi-directional, so each light lists all lights on either end of its lines.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow(1, new[] { 3, 4, 6 })]
    [DataRow(2, new[] { 5, 9 })]
    [DataRow(3, new[] { 1, 8 })]
    [DataRow(4, new[] { 1, 9 })]
    [DataRow(5, new[] { 2, 6, 7 })]
    [DataRow(6, new[] { 1, 5, 8, 9 })]
    [DataRow(7, new[] { 5, 8 })]
    [DataRow(8, new[] { 3, 6, 7 })]
    [DataRow(9, new[] { 2, 4, 6 })]
    public async Task TestParse(int light, int[] expected)
    {
        var connections = Puzzle06er.Parse(await ReadInput("puzzle06_1Exampleinput"));

        CollectionAssert.AreEqual(expected, connections[light].Order().ToArray(), $"light {light}");
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle06_1Exampleinput", 6)]
    [DataRow("puzzle06input", 1330)]
    public async Task Part1(string input, long expected)
    {
        var p = new Puzzle { Input = await ReadInput(input) };

        new Puzzle06().OnClickPart1(p).ToList();

        Assert.AreEqual(expected, p.Result1, p.DebugInfo1?.ToString());
    }

    /// <summary>
    /// With the example anchors the 3x3 example unfolds to
    /// <code>
    ///   x: 10 11 12
    /// y=20:  4  1  3
    /// y=21:  9  6  8
    /// y=22:  2  5  7
    /// </code>
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow(1, 11, 20)]
    [DataRow(2, 10, 22)]
    [DataRow(3, 12, 20)]
    [DataRow(4, 10, 20)]
    [DataRow(5, 11, 22)]
    [DataRow(6, 11, 21)]
    [DataRow(7, 12, 22)]
    [DataRow(8, 12, 21)]
    [DataRow(9, 10, 21)]
    public async Task TestOrientExample(int light, int x, int y)
    {
        var connections = Puzzle06er.Parse(await ReadInput("puzzle06_1Exampleinput"));

        var positions = Puzzle06er.FindOrientation(Puzzle06er.Unfold(connections), Puzzle06er.ExampleAnchors.Positions);

        Assert.AreEqual(new Position<int>(x, y), positions[light], $"light {light}");
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle06_1Exampleinput", "12,22")]
    [DataRow("puzzle06input", "35,54")]
    public async Task Part2(string input, string expected)
    {
        var p = new Puzzle { InputFile = input, Input = await ReadInput(input) };

        new Puzzle06().OnClickPart2(p).ToList();

        Assert.AreEqual(expected, p.Result2, p.DebugInfo2?.ToString());
    }

    private async Task<string> ReadInput(string input)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        return await streamReader.ReadToEndAsync();
    }
}
