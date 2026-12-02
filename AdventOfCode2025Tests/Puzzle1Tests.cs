namespace AdventOfCode2025.Tests.Puzzles;
using System.Text;
using Newtonsoft.Json;
using UI.Components.Layout;
using UI.Components.Pages.Year2025;

[TestClass]
public class Puzzle1Tests
{
    [TestMethod]
    [DataRow("puzzle01_1Exampleinput", 11)]
    [DataRow("puzzle01input", 936063)]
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

        Assert.AreEqual(expected, (int?)p.Result1, JsonConvert.SerializeObject(new
        {
            p.DebugInfo1,
            summy,
        }));
    }

    [TestMethod]
    [DataRow("puzzle01_1Exampleinput", 31)]
    [DataRow("puzzle01input", 23150395)]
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

        Assert.AreEqual(expected, (int?)p.Result2, JsonConvert.SerializeObject(new
        {
            p.DebugInfo2,
            simliarityScore,
        }));
    }
}
