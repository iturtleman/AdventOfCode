namespace AdventOfCode2026.Tests.Puzzles;

using System.Text;
using System.Text.Json;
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
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);

        var inputStr = (await streamReader.ReadToEndAsync());

        var groups = inputStr.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .GroupBy(a => a)
            .OrderByDescending(a => a.Count())
            .ThenByDescending(a => a.Key)
            .ToDictionary(grp => grp.Key, grp => grp.Count());

        var context = JsonSerializer.Serialize(new { groups });

        var actual = groups.Keys.Take(3).ToArray();
        Assert.AreEqual(expected, actual.Aggregate((a, b) => a * b), context);
        if (individualVals.Any())
        {
            CollectionAssert.AreEquivalent(individualVals, actual, context);
        }
    }

    [TestMethod]
    [DataRow("puzzle01_1Exampleinput", 193050, 45, 78, 55)]
    [DataRow("puzzle01input", 9623400)]
    public async Task TestFindStuff_2(string input, int expected, params int[] individualVals)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);

        var inputStr = (await streamReader.ReadToEndAsync());

        var groups = inputStr.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .GroupBy(a => a)
            .OrderBy(a => a.Count())
            .ThenByDescending(a => a.Key)
            .ToDictionary(grp => grp.Key, grp => grp.Count());

        var context = JsonSerializer.Serialize(new { groups });

        var actual = groups.Keys.Take(3).ToArray();
        Assert.AreEqual(expected, actual.Aggregate((a, b) => a * b), context);

        if (individualVals.Any())
        {
            CollectionAssert.AreEquivalent(individualVals, actual, context);
        }
    }
}
