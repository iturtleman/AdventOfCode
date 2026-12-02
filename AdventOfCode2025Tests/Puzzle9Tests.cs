namespace AdventOfCode2025.Tests.Puzzles;

using System.Diagnostics;
using System.Text;
using UI.Components.Layout;
using UI.Components.Pages.Year2025;

[TestClass]
public class Puzzle9Tests
{

    [TestMethod]
    [DataRow("puzzle09_1Exampleinput", "07,03", "11,01", true)]
    [DataRow("puzzle09_1Exampleinput", "09,07", "09,05", true)]
    [DataRow("puzzle09_1Exampleinput", "09,05", "02,03", true)]
    [DataRow("puzzle09_1Exampleinput", "07,03", "02,03", true)]
    [DataRow("puzzle09_1Exampleinput", "07,01", "02,03", false)]
    public async Task Part2(string input, string firstPos, string secondPos, bool expected)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var inputStr = await streamReader.ReadToEndAsync();
        var p = new Puzzle
        {
            Input = inputStr,
        };

        var beamer = new Puzzle9er(p.Input);
        var firstSplitty = firstPos.Split(',');
        var secondSplitty = secondPos.Split(',');
        var rekd = new Rectangle
        {
            Start = new (int.Parse(firstSplitty[0]), int.Parse(firstSplitty[1])),
            End =   new (int.Parse(secondSplitty[0]), int.Parse(secondSplitty[1])),
        };
        var actual = beamer.RectangleInPolygon(rekd);
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    [DataRow("puzzle09_1Exampleinput", "11,01", true)]
    [DataRow("puzzle09_1Exampleinput", "02,03", true)]
    [DataRow("puzzle09_1Exampleinput", "07,03", true)]
    [DataRow("puzzle09_1Exampleinput", "02,01", false)]
    [DataRow("puzzle09_1Exampleinput", "00,00", false)]
    public async Task InsidePolygon(string input, string firstPos, bool expected)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var inputStr = await streamReader.ReadToEndAsync();
        var p = new Puzzle
        {
            Input = inputStr,
        };

        var beamer = new Puzzle9er(p.Input);
        var firstSplitty = firstPos.Split(',');
        Assert.AreEqual(expected, beamer.InsidePolygon((int.Parse(firstSplitty[0]), int.Parse(firstSplitty[1]))));
    }

    [TestMethod]
    [DataRow("puzzle09_1Exampleinput", "11,01", true)]
    [DataRow("puzzle09_1Exampleinput", "02,03", true)]
    [DataRow("puzzle09_1Exampleinput", "07,03", true)]
    [DataRow("puzzle09_1Exampleinput", "02,01", false)]
    [DataRow("puzzle09_1Exampleinput", "00,00", false)]
    public async Task OnEdge(string input, string firstPos, bool expected)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var inputStr = await streamReader.ReadToEndAsync();
        var p = new Puzzle
        {
            Input = inputStr,
        };

        var beamer = new Puzzle9er(p.Input);
        var firstSplitty = firstPos.Split(',');
        Assert.AreEqual(expected, beamer.OnEdge((int.Parse(firstSplitty[0]), int.Parse(firstSplitty[1]))));
    }
    [TestMethod]
    [DataRow("puzzle09_1Exampleinput", "11,01,1", true)]
    [DataRow("puzzle09_1Exampleinput", "02,03,1", true)]
    [DataRow("puzzle09_1Exampleinput", "07,03,1", true)]
    [DataRow("puzzle09_1Exampleinput", "02,01,1", false)]
    [DataRow("puzzle09_1Exampleinput", "00,00,1", false)]
    public async Task VerticalEdgeCrosses(string input, string firstPos, bool expected)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var inputStr = await streamReader.ReadToEndAsync();
        var p = new Puzzle
        {
            Input = inputStr,
        };

        var beamer = new Puzzle9er(p.Input);
        var firstSplitty = firstPos.Split(',');
        Assert.AreEqual(expected, beamer.VerticalEdgeCrosses(int.Parse(firstSplitty[0]), int.Parse(firstSplitty[1]), int.Parse(firstSplitty[2])));
    }
    [TestMethod]
    [DataRow("puzzle09_1Exampleinput", "11,01,2", true)]
    [DataRow("puzzle09_1Exampleinput", "02,03,2", true)]
    [DataRow("puzzle09_1Exampleinput", "07,03,2", true)]
    [DataRow("puzzle09_1Exampleinput", "02,01,2", false)]
    [DataRow("puzzle09_1Exampleinput", "00,00,2", false)]
    public async Task HorizontalEdgeCrosses(string input, string firstPos, bool expected)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var inputStr = await streamReader.ReadToEndAsync();
        var p = new Puzzle
        {
            Input = inputStr,
        };

        var beamer = new Puzzle9er(p.Input);
        var firstSplitty = firstPos.Split(',');
        Assert.AreEqual(expected, beamer.HorizontalEdgeCrosses(int.Parse(firstSplitty[0]), int.Parse(firstSplitty[1]), int.Parse(firstSplitty[2])));
    }
}
