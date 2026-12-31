namespace AdventOfCode2026.Tests.Puzzles;

using System.Text;
using AdventOfCode2026.Puzzle10;
using UI.Components.Layout;
using UI.Components.Pages.Year2026;

[TestClass]
public class Puzzle10Tests
{
    /// <summary>
    /// The example splits into its three regions, each with its robots and as many shelters as needed.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow(0, 19, 7, 3, 3)]
    [DataRow(1, 25, 7, 4, 4)]
    [DataRow(2, 25, 9, 3, 3)]
    public async Task TestParseExample(int region, int cols, int rows, int robots, int shelters)
    {
        var regions = Puzzle10er.Parse(await ReadInput("puzzle10_1Exampleinput"));

        Assert.AreEqual(3, regions.Count);
        Assert.AreEqual(cols, regions[region].Cols);
        Assert.AreEqual(rows, regions[region].Rows);
        Assert.AreEqual(robots, regions[region].Count(tile => tile.Value.Value == Puzzle10er.Robot));
        Assert.AreEqual(shelters, regions[region].Count(tile => tile.Value.Value == Puzzle10er.Shelter));
    }

    /// <summary>
    /// The fewest instructions for each example region.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow(0, 28L)]
    [DataRow(1, 36L)]
    [DataRow(2, 48L)]
    public async Task TestMinimumInstructionsExample(int region, long expected)
    {
        var regions = Puzzle10er.Parse(await ReadInput("puzzle10_1Exampleinput"));

        Assert.AreEqual(expected, Puzzle10er.MinimumInstructions(regions[region]));
    }

    /// <summary>
    /// The fewest broadcast instructions for each example region.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow(0, 21L)]
    [DataRow(1, 16L)]
    [DataRow(2, 34L)]
    public async Task TestBroadcastInstructionsExample(int region, long expected)
    {
        var regions = Puzzle10er.Parse(await ReadInput("puzzle10_1Exampleinput"));

        Assert.AreEqual(expected, Puzzle10er.BroadcastInstructions(regions[region]));
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle10_1Exampleinput", 48384L)]
    [DataRow("puzzle10input", 41269702656L)]
    public async Task Part1(string input, long expected)
    {
        var p = new Puzzle { InputFile = input, Input = await ReadInput(input) };

        new Puzzle10().OnClickPart1(p).ToList();

        Assert.AreEqual(expected, p.Result1, p.DebugInfo1?.ToString());
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle10_1Exampleinput", 11424L)]
    [DataRow("puzzle10input", 965580000L)]
    public async Task Part2(string input, long expected)
    {
        var p = new Puzzle { InputFile = input, Input = await ReadInput(input) };

        new Puzzle10().OnClickPart2(p).ToList();

        Assert.AreEqual(expected, p.Result2, p.DebugInfo2?.ToString());
    }

    /// <summary>
    /// With debug on, the page yields a frame per search step (sampled) and still ends on the same answer. The last
    /// frame of each region has every robot on a shelter.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle10_1Exampleinput", 1, 48384L)]
    [DataRow("puzzle10_1Exampleinput", 2, 11424L)]
    [DataRow("puzzle10input", 1, 41269702656L)]
    [DataRow("puzzle10input", 2, 965580000L)]
    public async Task DebugFrames(string input, int part, long expected)
    {
        var p = new Puzzle { InputFile = input, Input = await ReadInput(input), DebugVisble = true };
        var regions = Puzzle10er.Parse(p.Input);
        var page = new Puzzle10();

        var frames = (part == 1
                ? page.OnClickPart1(p)
                : page.OnClickPart2(p))
            .OfType<Puzzle10Frame>()
            .ToList();
        var finals = frames
            .GroupBy(frame => frame.Title)
            .Select(region => region.Last())
            .ToList();

        Assert.AreEqual(expected, part == 1
            ? p.Result1
            : p.Result2);
        Assert.AreEqual(regions.Count, finals.Count);
        Assert.AreEqual(expected, finals.Aggregate(1L, (product, frame) => product * frame.Moves));
        foreach (var (final, region) in finals.Zip(regions))
        {
            Assert.AreEqual(region.Count(tile => tile.Value.Value == Puzzle10er.Robot), final.Robots.Count);
            Assert.IsTrue(final.Robots.All(robot => robot.ToShelter == 0), final.ToString());
        }
    }

    private async Task<string> ReadInput(string input)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        return await streamReader.ReadToEndAsync();
    }
}
