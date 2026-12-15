namespace AdventOfCode2026.Tests.Puzzles;

using System.Text;
using AdventOfCode2026.Puzzle3;
using UI.Components.Layout;
using UI.Components.Pages.Year2026;

[TestClass]
public class Puzzle03Tests
{
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle03_1Exampleinput_size01-1", 1)]
    [DataRow("puzzle03_1Exampleinput_size01-2", 1)]
    [DataRow("puzzle03_1Exampleinput_size01-3", 1)]
    [DataRow("puzzle03_1Exampleinput_size01-4", 1)]
    [DataRow("puzzle03_1Exampleinput_size02-1", 2)]
    [DataRow("puzzle03_1Exampleinput_size02-2", 2)]
    [DataRow("puzzle03_1Exampleinput_size02-3", 2)]
    [DataRow("puzzle03_1Exampleinput_size02-4", 2)]
    [DataRow("puzzle03_1Exampleinput_size05-1", 5)]
    [DataRow("puzzle03_1Exampleinput_size30-1", 30)]
    [DataRow("puzzle03input", 340)]
    public async Task Part1(string input, int expected)
    {
        var p = new Puzzle { Input = await ReadInput(input) };

        new Puzzle03().OnClickPart1(p).ToList();

        Assert.AreEqual(expected, p.Result1, p.DebugInfo1?.ToString());
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle03_2Exampleinput_size01-1", 1)]
    [DataRow("puzzle03_2Exampleinput_size01-2", 1)]
    [DataRow("puzzle03_2Exampleinput_size01-3", 1)]
    [DataRow("puzzle03_2Exampleinput_size01-4", 1)]
    [DataRow("puzzle03_2Exampleinput_size05-1", 5)]
    [DataRow("puzzle03_2Exampleinput_size06-1", 6)]
    [DataRow("puzzle03_2Exampleinput_size06-2", 6)]
    [DataRow("puzzle03_2Exampleinput_size196-1", 196)]
    [DataRow("puzzle03input", 1353)]
    public async Task Part2(string input, int expected)
    {
        var p = new Puzzle { Input = await ReadInput(input) };

        new Puzzle03().OnClickPart2(p).ToList();

        Assert.AreEqual(expected, p.Result2, p.DebugInfo2?.ToString());
    }

    private async Task<string> ReadInput(string input)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        return await streamReader.ReadToEndAsync();
    }
}
