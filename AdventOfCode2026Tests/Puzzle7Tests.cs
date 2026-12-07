namespace AdventOfCode2026.Tests.Puzzles;

using System.Text;
using AdventOfCode.Helpers;
using AdventOfCode2026.Puzzle7;
using UI.Components.Layout;
using UI.Components.Pages.Year2026;

[TestClass]
public class Puzzle7Tests
{
    /// <summary>
    /// Each example line parses to the matching kind of clue, in input order.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    public async Task TestParseExample()
    {
        var clues = Puzzle7er.Parse(await ReadInput("puzzle07_1Exampleinput"));

        Clue[] expected =
        [
            new AtClue { Name = "A", Position = new Position<long>(10606, 13707) },
            new OffsetClue { Name = "B", Offset = new Position<long>(17, -161), From = "A" },
            new OffsetClue { Name = "C", Offset = new Position<long>(-91, 60), From = "D" },
            new AtClue { Name = "E", Position = new Position<long>(10379, 13888) },
            new OffsetClue { Name = "G", Offset = new Position<long>(0, 0), From = "H" },
            new BetweenClue { Name = "SHOVEL", First = "F", Second = "C" },
            new AtClue { Name = "F", Position = new Position<long>(9960, 13817) },
            new BetweenClue { Name = "D", First = "E", Second = "B" },
        ];
        CollectionAssert.AreEqual(expected, clues.ToArray());
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle07_1Exampleinput", "10185,13797")]
    [DataRow("puzzle07input", "14260,19169")]
    public async Task Part1(string input, string expected)
    {
        var p = new Puzzle { InputFile = input, Input = await ReadInput(input) };

        new Puzzle07().OnClickPart1(p).ToList();

        Assert.AreEqual(Position<long>.Parse(expected), p.Result1, p.DebugInfo1?.ToString());
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle07_1Exampleinput", 0L)]
    //[DataRow("puzzle07input", )]
    public async Task Part2(string input, long expected)
    {
        var p = new Puzzle { InputFile = input, Input = await ReadInput(input) };

        new Puzzle07().OnClickPart2(p).ToList();

        Assert.AreEqual(expected, p.Result2, p.DebugInfo2?.ToString());
    }

    private async Task<string> ReadInput(string input)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        return await streamReader.ReadToEndAsync();
    }
}
