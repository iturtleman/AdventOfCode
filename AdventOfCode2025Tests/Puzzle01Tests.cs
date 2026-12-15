namespace AdventOfCode2025.Tests.Puzzles;
using System.Text;
using AdventOfCode2025.Puzzle1;
using Newtonsoft.Json;
using UI.Components.Layout;
using UI.Components.Pages.Year2025;

[TestClass]
public class Puzzle01Tests
{
    [TestMethod]
    [DataRow("puzzle01_1Exampleinput", 3)]
    [DataRow("puzzle01input", 1036)]
    public async Task TestCalibration_1(string input, int expected)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);

        var inputStr = (await streamReader.ReadToEndAsync());

        var p = new Puzzle
        {
            Input = inputStr,
        };

        var summy = new Puzzle01().OnClickPart1(p).ToList();

        Assert.AreEqual(expected, ((ZeroSafeCounterStep)p.Result1!).NumberOfZeroes, JsonConvert.SerializeObject(new
        {
            p.DebugInfo1,
            summy,
        }));
    }

    [TestMethod]
    [DataRow("puzzle01_1Exampleinput", 6)]
    [DataRow("puzzle01input", 6228)]
    public async Task TestCalibration_2(string input, int expected)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var inputStr = (await streamReader.ReadToEndAsync());

        var p = new Puzzle
        {
            Input = inputStr,
        };

        var simliarityScore = new Puzzle01().OnClickPart2(p).ToList();

        Assert.AreEqual(expected, ((ZeroSafeCounterStep)p.Result2!).NumberOfZeroesPart2, JsonConvert.SerializeObject(new
        {
            p.DebugInfo2,
            simliarityScore,
        }));
    }
}
