namespace AdventOfCode2024.Tests.Puzzles;

using System.Diagnostics;
using System.Text;
using Newtonsoft.Json;
using UI.Components.Layout;
using UI.Components.Pages.Year2024;

[TestClass]
public class Puzzle03Tests
{
    [TestMethod]
    [DataRow("xmul(2,4)%&mul[3,7]!@^do_not_mul(5,5)+mul(32,64]then(mul(11,8)mul(8,5))", 161)]
    public void Multiply(string input, int expected)
    {
        var actual = CorruptedMultiplierFixer.ParseLinePart1(input).ToList();
        int sum = actual.Select(a => a.Multiplied).Sum();
        Assert.AreEqual(expected, sum, JsonConvert.SerializeObject(new
        {
            input,
            expected,
            sum,
            actual,
        }, Formatting.Indented));
    }

    [TestMethod]
    [DataRow("xmul(2,4)%&mul[3,7]!@^do_not_mul(5,5)+mul(32,64]then(mul(11,8)mul(8,5))", 161)]
    [DataRow("xmul(2,4)&mul[3,7]!^don't()_mul(5,5)+mul(32,64](mul(11,8)undo()?mul(8,5))", 48)]
    public void MultiplyDoDoNot(string input, int expected)
    {
        var actual = CorruptedMultiplierFixer.ParseLinePart2(input).ToList();
        int sum = actual.Select(a => a.Multiplied).Sum();
        Assert.AreEqual(expected, sum, JsonConvert.SerializeObject(new
        {
            input,
            expected,
            sum,
            actual,
        }, Formatting.Indented));
    }

    [TestMethod]
    [DataRow("puzzle03_1Exampleinput", 161)]
    [DataRow("puzzle03input", 163931492)]
    public async Task Part1(string input, int expected)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var inputStr = await streamReader.ReadToEndAsync();
        var p = new Puzzle
        {
            Input = inputStr,
        };


        var sum = new Puzzle03().OnClickPart1(p).ToList();
        Assert.AreEqual(expected, p.Result1, JsonConvert.SerializeObject(new
        {
            expected,
            p.DebugInfo1,
        }, Formatting.Indented));
    }

    [TestMethod]
    [DataRow("puzzle03_1Exampleinput", 161)]
    [DataRow("puzzle03_2Exampleinput", 48)]
    [DataRow("puzzle03input", 76911921)]
    public async Task Part2(string input, int expected)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);

        var inputStr = await streamReader.ReadToEndAsync();
        var p = new Puzzle
        {
            Input = inputStr,
        };


        var sum = new Puzzle03().OnClickPart2(p).ToList();
        Assert.AreEqual(expected, p.Result2, JsonConvert.SerializeObject(new
        {
            expected,
            p.DebugInfo2,
        }, Formatting.Indented));
    }
}
