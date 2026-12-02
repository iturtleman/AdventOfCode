namespace AdventOfCode2026.Tests.Puzzles;

using System.Text;
using AdventOfCode2026.Puzzle2;
using UI.Components.Layout;
using UI.Components.Pages.Year2026;

[TestClass]
public class Puzzle2Tests
{
    [TestMethod]
    [DataRow("obbvb", 16)]
    [DataRow("roygbv", 11)]
    [DataRow("vbgyor", 30)]
    [DataRow("vvvvvv", 35)]
    public async Task Examples(string input, int expected, params int[] individualVals)
    {
        var p = new Puzzle { Input = input };

        var run = new Puzzle02().OnClickPart1(p).ToList();

        var result = (Puzzle2Result)p.DebugInfo1!;
        Assert.AreEqual((long)expected, p.Result1, result.ToString());
        if (individualVals.Any())
        {
            CollectionAssert.AreEqual(individualVals, result.Steps.ToArray(), result.ToString());
        }
    }

    [TestMethod]
    [DataRow("puzzle02_1Exampleinput", 16L)]
    [DataRow("puzzle02input", 3625L)]
    public async Task Part1(string input, long expected)
    {
        var p = new Puzzle { Input = await ReadInput(input) };

        var run = new Puzzle02().OnClickPart1(p).ToList();

        var result = p.DebugInfo1;
        Assert.AreEqual(expected, p.Result1, result?.ToString());
    }

    [TestMethod]
    [DataRow("rybryb", 32, "rrbbyy")]
    [DataRow("vrvbvg", 33, "rvvvbg")]
    [DataRow("groovyyoyo", 55, "")]
    [DataRow("roygbvroygbvroygbv", 103, "")]
    public void Part2Examples(string input, int expected, string rearranged)
    {
        var p = new Puzzle { Input = input };

        var run = new Puzzle02().OnClickPart2(p).ToList();

        var result = (Puzzle2Result)p.DebugInfo2!;
        Assert.AreEqual((long)expected, p.Result2, result.ToString());
        if (rearranged.Length > 0)
        {
            Assert.AreEqual(rearranged, result.Program, result.ToString());
        }
    }

    [TestMethod]
    [DataRow("puzzle02_1Exampleinput", 25L)]
    [DataRow("puzzle02input", 6007L)]
    public async Task Part2(string input, long expected)
    {
        var p = new Puzzle { Input = await ReadInput(input) };

        var run = new Puzzle02().OnClickPart2(p).ToList();

        Assert.AreEqual(expected, p.Result2, p.DebugInfo2?.ToString());
    }

    private async Task<string> ReadInput(string input)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        return await streamReader.ReadToEndAsync();
    }
}
