namespace AdventOfCode2025.Tests.Puzzles;

using System.Diagnostics;
using System.Text;
using AdventOfCode.Helpers;
using UI.Components.Layout;
using UI.Components.Pages.Year2025;

[TestClass]
public class Puzzle09Tests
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

        var beamer = new Puzzle09er(p.Input);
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

        var beamer = new Puzzle09er(p.Input);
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

        var beamer = new Puzzle09er(p.Input);
        var firstSplitty = firstPos.Split(',');
        Assert.AreEqual(expected, beamer.OnEdge((int.Parse(firstSplitty[0]), int.Parse(firstSplitty[1]))));
    }
    [TestMethod]
    // "minX,maxX,y": is there a vertical edge strictly between minX and maxX that strictly spans y?
    // Example vertical edges: x=7 y1..3, x=11 y1..7, x=9 y5..7, x=2 y3..5
    [DataRow("puzzle09_1Exampleinput", "1,8,2", true)]    // x=7 spans y=2
    [DataRow("puzzle09_1Exampleinput", "2,11,6", true)]   // x=9 spans y=6
    [DataRow("puzzle09_1Exampleinput", "0,12,4", true)]   // x=2 and x=11 span y=4
    [DataRow("puzzle09_1Exampleinput", "8,11,2", false)]  // only x=9 is between, and it doesn't reach y=2
    [DataRow("puzzle09_1Exampleinput", "3,7,2", false)]   // x=7 is on the boundary, not strictly between
    [DataRow("puzzle09_1Exampleinput", "1,8,3", false)]   // y=3 is x=7's endpoint, not strictly inside
    public async Task VerticalEdgeCrosses(string input, string firstPos, bool expected)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var inputStr = await streamReader.ReadToEndAsync();
        var p = new Puzzle
        {
            Input = inputStr,
        };

        var beamer = new Puzzle09er(p.Input);
        var firstSplitty = firstPos.Split(',');
        Assert.AreEqual(expected, beamer.VerticalEdgeCrosses(int.Parse(firstSplitty[0]), int.Parse(firstSplitty[1]), int.Parse(firstSplitty[2])));
    }
    [TestMethod]
    // "minY,maxY,x": is there a horizontal edge strictly between minY and maxY that strictly spans x?
    // Example horizontal edges: y=1 x7..11, y=7 x9..11, y=5 x2..9, y=3 x2..7
    [DataRow("puzzle09_1Exampleinput", "0,2,9", true)]    // y=1 spans x=9
    [DataRow("puzzle09_1Exampleinput", "2,6,5", true)]    // y=3 and y=5 span x=5
    [DataRow("puzzle09_1Exampleinput", "2,6,8", true)]    // y=5 spans x=8 (y=3 stops at 7)
    [DataRow("puzzle09_1Exampleinput", "1,3,9", false)]   // y=1 and y=3 are on the boundary, not strictly between
    [DataRow("puzzle09_1Exampleinput", "5,7,10", false)]  // no horizontal edge at y=6
    [DataRow("puzzle09_1Exampleinput", "0,2,12", false)]  // y=1 stops at x=11
    public async Task HorizontalEdgeCrosses(string input, string firstPos, bool expected)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var inputStr = await streamReader.ReadToEndAsync();
        var p = new Puzzle
        {
            Input = inputStr,
        };

        var beamer = new Puzzle09er(p.Input);
        var firstSplitty = firstPos.Split(',');
        Assert.AreEqual(expected, beamer.HorizontalEdgeCrosses(int.Parse(firstSplitty[0]), int.Parse(firstSplitty[1]), int.Parse(firstSplitty[2])));
    }
}
