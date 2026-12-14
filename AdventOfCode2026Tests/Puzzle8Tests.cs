namespace AdventOfCode2026.Tests.Puzzles;

using System.Text;
using AdventOfCode2026.Puzzle8;
using UI.Components.Layout;
using UI.Components.Pages.Year2026;

[TestClass]
public class Puzzle8Tests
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
        var parsed = Puzzle8er.Parse(await ReadInput(input));

        Assert.AreEqual(new Puzzle8Input { Seed = seed, StartPos = startPos, PasswordLength = passwordLength }, parsed);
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

        var actual = Puzzle8er.ExpoundString(input, ref cursor, ref length);

        Assert.AreEqual(expected, actual, $"step {step}");
        Assert.AreEqual(step, cursor, "cursor moves on by one");
        Assert.AreEqual(step + 1, length, "length grows by one");
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle08_1Exampleinput", "dceacbed")]
    [DataRow("puzzle08input", "ceacbede")]
    public async Task Part1(string input, string expected)
    {
        var p = new Puzzle { InputFile = input, Input = await ReadInput(input) };

        new Puzzle08().OnClickPart1(p).ToList();

        Assert.AreEqual(expected, p.Result1, p.DebugInfo1?.ToString());
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle08_1Exampleinput", "")]
    //[DataRow("puzzle08input", )]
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
