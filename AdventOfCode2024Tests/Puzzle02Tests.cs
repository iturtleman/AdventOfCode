namespace AdventOfCode2024.Tests.Puzzles;

using System.Diagnostics;
using System.Text;
using Newtonsoft.Json;
using UI.Components.Layout;
using UI.Components.Pages.Year2024;

[TestClass]
public class Puzzle02Tests
{

    [TestMethod]
    [DataRow("7 6 4 2 1", true)]
    [DataRow("1 2 7 8 9", false)]
    [DataRow("9 7 6 2 1", false)]
    [DataRow("1 3 2 4 5", false)]
    [DataRow("8 6 4 4 1", false)]
    [DataRow("1 3 6 7 9", true)]
    public void IsSafe(string input, bool expected)
    {
        var actual = SafeLevelChecker.WigglesCorrectly(input.Split(" ", StringSplitOptions.RemoveEmptyEntries).Select(int.Parse));
        Assert.AreEqual(expected, actual, JsonConvert.SerializeObject(new
        {
            input,
            expected,
        }, Formatting.Indented));
    }

    [TestMethod]
    [DataRow("7 6 4 2 1", true)]
    [DataRow("1 2 7 8 9", false)]
    [DataRow("9 7 6 2 1", false)]
    [DataRow("1 3 2 5 4", false)]
    [DataRow("1 3 2 4 5", true)]
    [DataRow("8 6 4 4 1", true)]
    [DataRow("1 3 6 7 9", true)]
    [DataRow("3 6 9 9 9", false)]
    public void IsSafeTolerant(string input, bool expected)
    {
        var actual = SafeLevelChecker
            .WigglesCorrectlyTolerant(input.Split(" ", StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToList(), 1);
        Assert.AreEqual(expected, actual, JsonConvert.SerializeObject(new
        {
            input,
            expected,
        }, Formatting.Indented));
    }

    [TestMethod]
    [DataRow("puzzle02_1Exampleinput", 2)]
    [DataRow("puzzle02input", 585)]
    public async Task TestCalibration_1(string input, int expected)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);


        var inputStr = (await streamReader.ReadToEndAsync());

        var p = new Puzzle
        {
            Input = inputStr,
        };


        var evaluatedSafe = new Puzzle02().OnClickPart1(p); ;

        Trace.WriteLine(JsonConvert.SerializeObject(new
        {
            evaluatedSafe,
            p.DebugInfo1,
        }, Formatting.Indented));
        Assert.AreEqual(expected, p.Result1);
    }

    [TestMethod]
    [DataRow("puzzle02_1Exampleinput", 4)]
    [DataRow("puzzle02input", 626)]
    public async Task TestCalibration_2(string input, int expected)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);

        var inputStr = (await streamReader.ReadToEndAsync());

        var p = new Puzzle
        {
            Input = inputStr,
        };


        var evaluatedSafe = new Puzzle02().OnClickPart2(p);

        Trace.WriteLine(JsonConvert.SerializeObject(new
        {
            evaluatedSafe,
            p.DebugInfo2,
        }, Formatting.Indented));
        Assert.AreEqual(expected, p.Result2);
    }
}
