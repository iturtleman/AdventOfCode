namespace AdventOfCode2026.Tests.Puzzles;

using System.Text;
using Newtonsoft.Json;
using UI.Components.Layout;
using UI.Components.Pages;

[TestClass]
public class Puzzle1Tests
{
    [TestMethod]
    [DataRow("puzzle01_1Exampleinput", 186276, 76, 57, 43)]
    [DataRow("puzzle01input", 936063)]
    public async Task TestFindStuff_1(string input, int expected, int[] individualVals)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);

        var inputStr = (await streamReader.ReadToEndAsync());

        var groups = input.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(long.Parse)
            .GroupBy(a => a)
            .OrderByDescending(a => a.Count())
            .ToDictionary(grp => grp.Key, grp => grp.Count());

        CollectionAssert.AreEqual(individualVals, groups.Values.Take(3).ToArray());
        Assert.AreEqual(expected, groups.Values.Take(3).Aggregate((a, b) => a * b));
    }

    [TestMethod]
    [DataRow("puzzle01_1Exampleinput", 31)]
    [DataRow("puzzle01input", 23150395)]
    public async Task TestCalibration_2(string input, int expected)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);

        var inputStr = (await streamReader.ReadToEndAsync());

        var groups = input.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(long.Parse)
            .GroupBy(a => a)
            .OrderByDescending(a => a.Count())
            .ToDictionary(grp => grp.Key, grp => grp.Count());

        Assert.AreEqual(expected, groups.Values.Take(3).Aggregate((a, b) => a * b));
    }
}
