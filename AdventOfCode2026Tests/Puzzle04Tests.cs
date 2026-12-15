namespace AdventOfCode2026.Tests.Puzzles;

using System.Text;
using AdventOfCode2026.Puzzle4;
using UI.Components.Layout;
using UI.Components.Pages.Year2026;

[TestClass]
public class Puzzle04Tests
{
    /// <summary>
    /// Cross-check each example line on its own: the minimal text that produces it.
    /// '?' can be any color, so more than one answer can be minimal: <paramref name="expected"/> is one of them,
    /// and the answer must be just as short and also produce the line.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("rgbrgbrgbr", "rgb")]
    [DataRow("?rv", "vr")]
    [DataRow("o??v???y", "ovyvo")]
    [DataRow("??bg?v??", "bvbg")]
    [DataRow("??b?????", "b")]
    [DataRow("???", "r")]
    [DataRow("rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r", "rrovbrgogryybvro")]
    public void TestMinimalInstructions(string line, string expected)
    {
        var actual = Puzzle04er.GetMinimalInstructionsToProduceBarcode(line);

        Assert.IsTrue(Produces(expected, line), $"expected `{expected}` doesn't produce {line}");
        Assert.AreEqual(expected.Length, actual.Length, $"{line}: expected like `{expected}`, got `{actual}`");
        Assert.IsTrue(Produces(actual, line), $"`{actual}` doesn't produce {line}");
    }

    /// <summary>
    /// Repeating <paramref name="instructions"/> matches every known color in <paramref name="line"/>.
    /// </summary>
    private static bool Produces(string instructions, string line)
    {
        return line
            .Select((color, position) => (color, position))
            .All(known => known.color == '?' || known.color == instructions[known.position % instructions.Length]);
    }
    
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle04_1Exampleinput", 16)]
    [DataRow("puzzle04input", 7835)]
    public async Task Part1(string input, int expected)
    {
        var p = new Puzzle { Input = await ReadInput(input) };

        new Puzzle04().OnClickPart1(p).ToList();

        var result = (Puzzle04Result)p.DebugInfo1!;
        Assert.AreEqual(expected, p.Result1, result.ToString());
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle04_2Exampleinput", 16)]
    [DataRow("puzzle04input", 1832)]
    public async Task Part2(string input, int expected)
    {
        var p = new Puzzle { Input = await ReadInput(input) };

        new Puzzle04().OnClickPart2(p).ToList();

        Assert.AreEqual(expected, p.Result2, p.DebugInfo2?.ToString());
    }

    private async Task<string> ReadInput(string input)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        return await streamReader.ReadToEndAsync();
    }
}
