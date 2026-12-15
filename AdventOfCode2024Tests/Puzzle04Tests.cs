namespace AdventOfCode2024.Tests.Puzzles;

using System.Diagnostics;
using System.Text;
using Newtonsoft.Json;
using UI.Components.Layout;
using UI.Components.Pages.Year2024;

[TestClass]
public class Puzzle04Tests
{

    [TestMethod]
    [DataRow("puzzle04_1Exampleinput", 18)]
    [DataRow("puzzle04input", 2390)]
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
    [DataRow("puzzle04_1Exampleinput", 9)]
    [DataRow("puzzle04input", 1809)]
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
