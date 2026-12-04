namespace AdventOfCode2026.Tests.Puzzles;

using System.Text;
using AdventOfCode2026.Puzzle4;
using UI.Components.Layout;
using UI.Components.Pages.Year2026;

[TestClass]
public class Puzzle4Tests
{
    /// <summary>
    /// Cross-check each example line on its own: the minimal text that produces it.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("rgbrgbrgbr", "rgb")]
    [DataRow("?rv", "vr")]
    [DataRow("o??v???y", "ovyvo")]
    [DataRow("??bg?v??", "bvbg")]
    [DataRow("??b?????", "b")]
    [DataRow("???", "r")]
    public void TestMinimalInstructions(string line, string expected)
    {
        Assert.AreEqual(expected, Puzzle4er.GetMinimalInstructionsToProduceBarcode(line), line);
    }
    
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle04_1Exampleinput", 16)]
    [DataRow("puzzle04input", 7835)]
    public async Task Part1(string input, int expected)
    {
        var p = new Puzzle { Input = await ReadInput(input) };

        new Puzzle04().OnClickPart1(p).ToList();

        var result = (Puzzle4Result)p.DebugInfo1!;
        Assert.AreEqual(expected, p.Result1, result.ToString());
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [Ignore("Expected answers not known yet")]
    [DataRow("puzzle04_1Exampleinput", 0)]
    public async Task Part2(string input, int expected)
    {
        var p = new Puzzle { Input = await ReadInput(input) };

        new Puzzle04().OnClickPart2(p).ToList();

        Assert.AreEqual(expected, p.Result2, p.DebugInfo2?.ToString());
    }

    private async Task<string> ReadInput(string input)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        return await streamReader.ReadToEndAsync();
    }
}
