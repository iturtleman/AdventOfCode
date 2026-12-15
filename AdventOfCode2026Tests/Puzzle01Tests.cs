namespace AdventOfCode2026.Tests.Puzzles;

using System.Text;
using AdventOfCode2026.Puzzle1;
using UI.Components.Layout;
using UI.Components.Pages.Year2026;

[TestClass]
public class Puzzle01Tests
{
    [TestMethod]
    [DataRow("puzzle01_1Exampleinput", 186276, 76, 57, 43)]
    [DataRow("puzzle01input", 43117448)]
    public async Task TestFindStuff_1(string input, int expected, params int[] individualVals)
    {
        var p = new Puzzle { Input = await ReadInput(input) };

        new Puzzle01().OnClickPart1(p).ToList();

        var result = (SupplyRailwayResult)p.DebugInfo1!;
        Assert.AreEqual(expected, p.Result1, result.ToString());
        if (individualVals.Any())
        {
            CollectionAssert.AreEquivalent(individualVals, result.Top, result.ToString());
        }
    }

    [TestMethod]
    [DataRow("puzzle01_1Exampleinput", 193050, 45, 78, 55)]
    [DataRow("puzzle01input", 9623400)]
    public async Task TestFindStuff_2(string input, int expected, params int[] individualVals)
    {
        var p = new Puzzle { Input = await ReadInput(input) };

        new Puzzle01().OnClickPart2(p).ToList();

        var result = (SupplyRailwayResult)p.DebugInfo2!;
        Assert.AreEqual(expected, p.Result2, result.ToString());
        if (individualVals.Any())
        {
            CollectionAssert.AreEquivalent(individualVals, result.Top, result.ToString());
        }
    }

    private async Task<string> ReadInput(string input)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        return await streamReader.ReadToEndAsync();
    }
}
