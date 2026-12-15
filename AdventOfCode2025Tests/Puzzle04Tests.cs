namespace AdventOfCode2025.Tests.Puzzles;

using System.Diagnostics;
using System.Text;
using Newtonsoft.Json;
using UI.Components.Layout;
using UI.Components.Pages.Year2025;

[TestClass]
public class Puzzle04Tests
{

    [TestMethod]
    [DataRow("puzzle04_1Exampleinput", 13)]
    [DataRow("puzzle04input", 1428)]
    public async Task Part1(string input, int expected)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var inputStr = await streamReader.ReadToEndAsync();
        var p = new Puzzle
        {
            Input = inputStr,
        };


        var sum = new Puzzle04().OnClickPart1(p).ToList();
        Assert.AreEqual(expected, p.Result1, JsonConvert.SerializeObject(new
        {
            input,
            expected,
            p.DebugInfo1,
        }, Formatting.Indented));
    }

    [TestMethod]
    [DataRow("puzzle04_1Exampleinput", 43)]
    [DataRow("puzzle04input", 8936)]
    public async Task Part2(string input, int expected)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var inputStr = await streamReader.ReadToEndAsync();
        var p = new Puzzle
        {
            Input = inputStr,
        };


        var sum = new Puzzle04().OnClickPart2(p).ToList();
        Assert.AreEqual(expected, p.Result2, JsonConvert.SerializeObject(new
        {
            input,
            expected,
            p.DebugInfo2,
        }, Formatting.Indented));
    }
}
