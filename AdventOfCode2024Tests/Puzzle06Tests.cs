namespace AdventOfCode2024.Tests.Puzzles;

using System.Diagnostics;
using System.Text;
using Newtonsoft.Json;
using UI.Components.Layout;
using UI.Components.Pages.Year2024;

[TestClass]
public class Puzzle06Tests
{

    [TestMethod]
    [DataRow("puzzle06_1Exampleinput", 41)]
    [DataRow("puzzle06input", 4778)]
    public async Task Part1(string input, int expected)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var inputStr = await streamReader.ReadToEndAsync();
        var p = new Puzzle
        {
            Input = inputStr,
            DelayTime = TimeSpan.Zero,
        };

        var pNum = new Puzzle06();
        var steps = pNum.OnClickPart1(p).ToList();
        var sum = pNum.GuardedRoom!.StepsTaken1;
        Assert.AreEqual(expected, p.Result1, JsonConvert.SerializeObject(new
        {
            input,
            expected,
            p.DebugInfo1,
        }, Formatting.Indented));
    }

    [TestMethod]
    [DataRow("puzzle06_1Exampleinput", 6)]
    [DataRow("puzzle06input", 1618)]
    public async Task Part2(string input, int expected)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var inputStr = await streamReader.ReadToEndAsync();
        var p = new Puzzle
        {
            Input = inputStr,
            DelayTime = TimeSpan.Zero,
            MaxRunTime = TimeSpan.FromMinutes(5),
        };

        var pNum = new Puzzle06();
        var steps = pNum.OnClickPart2(p).ToList();
        var sum = pNum.GuardedRoom!.StepsTaken1;
        Assert.AreEqual(expected, p.Result2, JsonConvert.SerializeObject(new
        {
            input,
            expected,
            p.DebugInfo2,
        }, Formatting.Indented));
    }
}
