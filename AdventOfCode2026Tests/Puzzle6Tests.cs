namespace AdventOfCode2026.Tests.Puzzles;

using System.Text;
using AdventOfCode2026.Puzzle6;
using UI.Components.Layout;
using UI.Components.Pages.Year2026;

[TestClass]
public class Puzzle6Tests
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
        var connections = Puzzle6er.Parse(await ReadInput("puzzle06_1Exampleinput"));

        CollectionAssert.AreEqual(expected, connections[light].Order().ToArray(), $"light {light}");
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle06_1Exampleinput", 6)]
    [DataRow("puzzle06input", 6)]
    public async Task Part1(string input, long expected)
    {
        var p = new Puzzle { Input = await ReadInput(input) };

        new Puzzle06().OnClickPart1(p).ToList();

        Assert.AreEqual(expected, p.Result1, p.DebugInfo1?.ToString());
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [Ignore("Expected answers not known yet")]
    [DataRow("puzzle06_1Exampleinput", 0L)]
    public async Task Part2(string input, long expected)
    {
        var p = new Puzzle { Input = await ReadInput(input) };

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
