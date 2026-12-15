namespace AdventOfCode2026.Tests.Puzzles;

using System.Text;
using AdventOfCode2026.Puzzle8;
using UI.Components.Layout;
using UI.Components.Pages.Year2026;

[TestClass]
public class Puzzle08Tests
{
    /// <summary>
    /// The three "Key: value" lines parse to the seed, password start and password length.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle08_1Exampleinput", "abcde", 60, 8)]
    [DataRow("puzzle08input", "krdhjtcf", 1589, 16)]
    public async Task TestParse(string input, string seed, int startPos, int passwordLength)
    {
        var parsed = Puzzle08er.Parse(await ReadInput(input));

        Assert.AreEqual(new Puzzle08Input { Seed = seed, StartPos = startPos, PasswordLength = passwordLength }, parsed);
    }

    /// <summary>
    /// One round of growing the example seed: step n reverses the n characters starting at n − 1 and appends them,
    /// then moves the cursor and length on by one each.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow(1, "abcde", "abcdea")]
    [DataRow(2, "abcdea", "abcdeacb")]
    [DataRow(3, "abcdeacb", "abcdeacbedc")]
    [DataRow(4, "abcdeacbedc", "abcdeacbedccaed")]
    [DataRow(5, "abcdeacbedccaed", "abcdeacbedccaedebcae")]
    [DataRow(6, "abcdeacbedccaedebcae", "abcdeacbedccaedebcaecdebca")]
    [DataRow(7, "abcdeacbedccaedebcaecdebca", "abcdeacbedccaedebcaecdebcaaccdebc")]
    [DataRow(8, "abcdeacbedccaedebcaecdebcaaccdebc", "abcdeacbedccaedebcaecdebcaaccdebcdeaccdeb")]
    [DataRow(9, "abcdeacbedccaedebcaecdebcaaccdebcdeaccdeb", "abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccde")]
    [DataRow(10, "abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccde", "abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccdeacbedeaccd")]
    [DataRow(11, "abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccdeacbedeaccd", "abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccdeacbedeaccdceacbedeacc")]
    public void TestExpoundString(int step, string input, string expected)
    {
        var cursor = step - 1;
        var length = step;

        var actual = Puzzle08er.ExpoundString(input, ref cursor, ref length);

        Assert.AreEqual(expected, actual, $"step {step}");
        Assert.AreEqual(step, cursor, "cursor moves on by one");
        Assert.AreEqual(step + 1, length, "length grows by one");
    }

    /// <summary>
    /// Tracing a character back to the seed gives the same letter as growing the string round by round.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("abcde")]
    [DataRow("krdhjtcf")]
    public void TestCharAtMatchesGrownString(string seed)
    {
        var cursor = 0;
        var length = 1;
        var grown = seed;
        while (grown.Length < 5000)
        {
            grown = Puzzle08er.ExpoundString(grown, ref cursor, ref length);
        }

        var traced = new string(Enumerable.Range(0, grown.Length).Select(index => Puzzle08er.CharAt(seed, index)).ToArray());

        Assert.AreEqual(grown, traced);
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle08_1Exampleinput", "dceacbed")]
    [DataRow("puzzle08input", "dctjhkfcdrjhdctj")]
    public async Task Part1(string input, string expected)
    {
        var p = new Puzzle { InputFile = input, Input = await ReadInput(input) };

        new Puzzle08().OnClickPart1(p).ToList();

        Assert.AreEqual(expected, p.Result1, p.DebugInfo1?.ToString());
    }

    /// <summary>
    /// Part 2's way of reading the password, given Part 1's start (no offset, made 0-based), finds Part 1's answer.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle08_1Exampleinput", "dceacbed")]
    [DataRow("puzzle08input", "dctjhkfcdrjhdctj")]
    public async Task TestCalculatePart2WithPart1Start(string input, string expected)
    {
        var parsed = Puzzle08er.Parse(await ReadInput(input));

        var actual = Puzzle08er.CalculatePart2(parsed.Seed, parsed.PasswordLength, parsed.StartPos - 1);

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle08_1Exampleinput", "edebcaac")]
    [DataRow("puzzle08input", "kfcthjrdkfcchkfc")]
    public async Task Part2(string input, string expected)
    {
        var p = new Puzzle { InputFile = input, Input = await ReadInput(input) };

        new Puzzle08().OnClickPart2(p).ToList();

        Assert.AreEqual(expected, p.Result2, p.DebugInfo2?.ToString());
    }

    private async Task<string> ReadInput(string input)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        return await streamReader.ReadToEndAsync();
    }
}
