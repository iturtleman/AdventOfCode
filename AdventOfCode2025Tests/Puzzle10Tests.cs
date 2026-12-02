namespace AdventOfCode2025.Tests.Puzzles;

using System.Diagnostics;
using System.Text;
using System.Text.Json;
using UI.Components.Layout;

[TestClass]
public class Puzzle10Tests
{
    [TestMethod]
    [DataRow("puzzle10_1Exampleinput", 33)]
    [DataRow("puzzle10input", 33)]
    [Timeout(30*1000)]
    public async Task Part2(string input, int expected)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var inputStr = await streamReader.ReadToEndAsync();
        var p = new Puzzle
        {
            Input = inputStr,
        };

        var helper = new Puzzle10er(p.Input);

        List<TurnedOnResult> res = [];
        foreach (var machineRes in Puzzle10er.TurnThemOn(helper.Machines, part2: true))
        {
            res.Add(machineRes);
            Trace.WriteLine(machineRes);
        }

        var actual = res.Sum(r => r.BestSolution.StepsSoFar.Count);
        Assert.AreEqual(expected, actual, JsonSerializer.Serialize(actual));
    }
}
