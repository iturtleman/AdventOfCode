namespace AdventOfCode2026.Tests.Puzzles;

using System.Text;
using AdventOfCode2026.Puzzle5;
using UI.Components.Layout;
using UI.Components.Pages.Year2026;

[TestClass]
public class Puzzle5Tests
{
    /// <summary>
    /// Cross-check each example line on its own: pressing its buttons from 0 produces its target.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("(no buttons pushed)", 0L)]
    [DataRow("[9][oct][bksp]", 1L)]
    [DataRow("[9][/2][/2]", 2L)]
    [DataRow("[9][/2]", 4L)]
    [DataRow("[9][oct][/2]", 5L)]
    [DataRow("[9][*9][bksp]", 8L)]
    [DataRow("[9]", 9L)]
    [DataRow("[9][oct]", 11L)]
    [DataRow("[9][oct][oct]", 13L)]
    [DataRow("[9][/2][*9]", 36L)]
    [DataRow("[9][*9][/2]", 40L)]
    [DataRow("[9][9][/2]", 49L)]
    [DataRow("[9][*9]", 81L)]
    [DataRow("[9][*9][1->9]", 89L)]
    [DataRow("[9][9]", 99L)]
    [DataRow("[9][oct][9]", 119L)]
    [DataRow("[9][*9][oct]", 121L)]
    [DataRow("[9][9][oct]", 143L)]
    [DataRow("[9][*9][*9]", 729L)]
    [DataRow("[9][*9][9]", 819L)]
    [DataRow("[9][9][*9]", 891L)]
    [DataRow("[9][9][9]", 999L)]
    public void TestButtons(string buttons, long expected)
    {
        Assert.AreEqual(expected, Puzzle5er.Run(Puzzle5er.ParseButtons(buttons)), buttons);
    }

    /// <summary>
    /// Each button example from the puzzle text.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow(0L, "3", 3L)]
    [DataRow(3L, "3", 33L)]
    [DataRow(0L, "*11", 0L)]
    [DataRow(123L, "*11", 1353L)]
    [DataRow(118L, "/7", 16L)]
    [DataRow(16L, "/7", 2L)]
    [DataRow(101L, "1->8", 808L)]
    [DataRow(0L, "0->8", 8L)]
    [DataRow(123L, "oct", 173L)]
    [DataRow(173L, "oct", 255L)]
    [DataRow(26L, "bksp", 2L)]
    [DataRow(2L, "bksp", 0L)]
    [DataRow(0L, "bksp", 0L)]
    public void TestPress(long value, string button, long expected)
    {
        Assert.AreEqual(expected, FancyMicrowaveButton.Parse(button).Press(value), $"{value} [{button}]");
    }

    /// <summary>
    /// Each kind of button parses to the right action and prints back as the puzzle writes it.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("9", ButtonAction.Append)]
    [DataRow("*11", ButtonAction.Multiply)]
    [DataRow("/2", ButtonAction.Divide)]
    [DataRow("1->9", ButtonAction.Replace)]
    [DataRow("oct", ButtonAction.Octal)]
    [DataRow("bksp", ButtonAction.Backspace)]
    public void TestParseButton(string label, ButtonAction expected)
    {
        var button = FancyMicrowaveButton.Parse(label);

        Assert.AreEqual(expected, button.Action, label);
        Assert.AreEqual($"[{label}]", button.ToString());
    }

    /// <summary>
    /// The example's buttons reach exactly the 22 listed numbers in at most three presses, each by the way found.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    public async Task TestReachableExample()
    {
        var buttons = Puzzle5er.Parse(await ReadInput("puzzle05_1Exampleinput"));

        var reachable = Puzzle5er.Reachable(buttons, Puzzle5er.MaxPresses);

        long[] expected = [0, 1, 2, 4, 5, 8, 9, 11, 13, 36, 40, 49, 81, 89, 99, 119, 121, 143, 729, 819, 891, 999];
        CollectionAssert.AreEqual(expected, reachable.Keys.Order().ToArray());
        Assert.IsTrue(reachable.All(entry => Puzzle5er.Run(entry.Value) == entry.Key));
        Assert.IsTrue(reachable.Values.All(way => way.Count <= Puzzle5er.MaxPresses));
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle05_1Exampleinput", 4268L)]
    [DataRow("puzzle05input", 18827L)]
    public async Task Part1(string input, long expected)
    {
        var p = new Puzzle { Input = await ReadInput(input) };

        new Puzzle05().OnClickPart1(p).ToList();

        Assert.AreEqual(expected, p.Result1, p.DebugInfo1?.ToString());
    }

    /// <summary>
    /// Part 2's four-digit screen: a press that would go past 9999 does nothing.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow(4096L, "*2", 8192L)]
    [DataRow(8192L, "*2", 8192L)]
    [DataRow(999L, "9", 9999L)]
    [DataRow(9999L, "9", 9999L)]
    [DataRow(9999L, "oct", 9999L)]
    public void TestPressWithLimit(long value, string button, long expected)
    {
        Assert.AreEqual(expected, FancyMicrowaveButton.Parse(button).Press(value, Puzzle5er.MaxDisplay), $"{value} [{button}]");
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle05_1Exampleinput", 35332647L)]
    [DataRow("puzzle05input", 40752998L)]
    public async Task Part2(string input, long expected)
    {
        var p = new Puzzle { Input = await ReadInput(input) };

        new Puzzle05().OnClickPart2(p).ToList();

        Assert.AreEqual(expected, p.Result2, p.DebugInfo2?.ToString());
    }

    private async Task<string> ReadInput(string input)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        return await streamReader.ReadToEndAsync();
    }
}
