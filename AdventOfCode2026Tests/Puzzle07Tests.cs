namespace AdventOfCode2026.Tests.Puzzles;

using System.Text;
using AdventOfCode.Helpers;
using AdventOfCode2026.Puzzle7;
using UI.Components.Layout;
using UI.Components.Pages.Year2026;

[TestClass]
public class Puzzle07Tests
{
    /// <summary>
    /// Each example line parses to the matching kind of clue, in input order.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    public async Task TestParseExample()
    {
        var clues = Puzzle07er.Parse(await ReadInput("puzzle07_1Exampleinput"));

        Clue[] expected =
        [
            new AtClue { Name = "A", Position = new Position<long>(10606, 13707) },
            new OffsetClue { Name = "B", Offset = new Position<long>(17, -161), From = "A" },
            new OffsetClue { Name = "C", Offset = new Position<long>(-91, 60), From = "D" },
            new AtClue { Name = "E", Position = new Position<long>(10379, 13888) },
            new OffsetClue { Name = "G", Offset = new Position<long>(0, 0), From = "H" },
            new BetweenClue { Name = "SHOVEL", First = "F", Second = "C" },
            new AtClue { Name = "F", Position = new Position<long>(9960, 13817) },
            new BetweenClue { Name = "D", First = "E", Second = "B" },
        ];
        CollectionAssert.AreEqual(expected, clues.ToArray());
    }

    /// <summary>
    /// Every example name that can be placed, working "between" as the midpoint. G can't be placed: H is never given.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("A", "10606,13707")]
    [DataRow("B", "10623,13546")]
    [DataRow("C", "10410,13777")]
    [DataRow("D", "10501,13717")]
    [DataRow("E", "10379,13888")]
    [DataRow("F", "9960,13817")]
    [DataRow("SHOVEL", "10185,13797")]
    public async Task TestResolveAllExample(string name, string expected)
    {
        var positions = Puzzle07er.ResolveAll(Puzzle07er.Parse(await ReadInput("puzzle07_1Exampleinput")));

        Assert.AreEqual(Position<long>.Parse(expected), positions[name], name);
        Assert.IsFalse(positions.ContainsKey("G"));
    }

    /// <summary>
    /// G is the only example item that can't be placed: it is offset from H, and no clue gives H.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    public async Task TestUnplacedExample()
    {
        var clues = Puzzle07er.Parse(await ReadInput("puzzle07_1Exampleinput"));

        var unplaced = Puzzle07er.Unplaced(clues, Puzzle07er.ResolveAll(clues));

        Assert.AreEqual(1, unplaced.Count);
        Assert.AreEqual("G", unplaced[0].Name);
        Assert.AreEqual("G is +0,+0 from H", unplaced[0].Clues.Single().ToString());
        CollectionAssert.AreEqual(new[] { "H" }, unplaced[0].WaitingOn.ToArray());
        CollectionAssert.AreEqual(new[] { "H" }, unplaced[0].NeverGiven.ToArray());
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle07_1Exampleinput", "10185,13797")]
    [DataRow("puzzle07input", "14260,19169")]
    public async Task Part1(string input, string expected)
    {
        var p = new Puzzle { InputFile = input, Input = await ReadInput(input) };

        new Puzzle07().OnClickPart1(p).ToList();

        Assert.AreEqual(Position<long>.Parse(expected), p.Result1, p.DebugInfo1?.ToString());
    }

    /// <summary>
    /// Cross-check: each Part 2 solver agrees with Part 1's answer for the shovel.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle07_1Exampleinput", "10185,13797")]
    [DataRow("puzzle07input", "14260,19169")]
    public async Task TestSolvePositionMatchesPart1(string input, string expected)
    {
        var clues = Puzzle07er.Parse(await ReadInput(input));

        foreach (var (method, solve) in Puzzle07er.Solvers)
        {
            Assert.AreEqual(Position<long>.Parse(expected), solve("SHOVEL", clues), method);
        }
    }

    /// <summary>
    /// G (offset from H, which nothing gives) isn't pinned down by the example's clues, so no solver gives an answer.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    public async Task TestSolvePositionUndetermined()
    {
        var clues = Puzzle07er.Parse(await ReadInput("puzzle07_1Exampleinput"));

        foreach (var (method, solve) in Puzzle07er.Solvers)
        {
            Assert.IsNull(solve("G", clues), method);
        }
    }

    /// <summary>
    /// Part 2 has no example (the example has no X).
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle07input", "14150,13947")]
    public async Task Part2(string input, string expected)
    {
        var p = new Puzzle { InputFile = input, Input = await ReadInput(input) };

        new Puzzle07().OnClickPart2(p).ToList();

        Assert.AreEqual(Position<long>.Parse(expected), p.Result2, p.DebugInfo2?.ToString());
        foreach (var solution in ((Puzzle07Result)p.DebugInfo2!).Solutions)
        {
            Assert.AreEqual(Position<long>.Parse(expected), solution.Answer, solution.ToString());
        }

        Console.WriteLine(p.Result2Str);
    }

    /// <summary>
    /// Propagation's records: the two clues about MKVN (between CB and KW, between FQJW and CB) link KW to FQJW at
    /// offset 0, so they share a root and end up at the same position.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    public async Task TestPropagationLinksKwToFqjw()
    {
        var clues = Puzzle07er.Parse(await ReadInput("puzzle07input"));

        var network = Puzzle07Propagation.Propagate(clues);

        Assert.AreEqual(network.Find("FQJW"), network.Find("KW"));
        Assert.AreEqual(network.PositionOf("FQJW"), network.PositionOf("KW"));
    }

    /// <summary>
    /// The example has no two names at one place; every shared position lists at least two names, each once.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle07_1Exampleinput")]
    [DataRow("puzzle07input")]
    public async Task TestSharedLabels(string input)
    {
        var clues = Puzzle07er.Parse(await ReadInput(input));
        var network = Puzzle07Propagation.Propagate(clues);

        var shared = Puzzle07Propagation.SharedLabels(clues, network);

        Assert.IsTrue(shared.All(label => label.Names.Count > 1 && label.Names.Distinct().Count() == label.Names.Count));
        Assert.IsTrue(shared.All(label => label.Names.All(name => network.PositionOf(name) == label.Position)));
        Assert.AreEqual(input == "puzzle07input", shared.Count > 0, string.Join("; ", shared.Take(5)));
        Console.WriteLine($"{shared.Count} shared positions, {shared.Sum(label => label.Names.Count)} names");
    }

    private async Task<string> ReadInput(string input)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        return await streamReader.ReadToEndAsync();
    }
}
