namespace AdventOfCode2026.Tests.Puzzles;

using System.Text;
using AdventOfCode2026.Puzzle11;
using UI.Components.Layout;
using UI.Components.Pages.Year2026;

[TestClass]
public class Puzzle11Tests
{
    /// <summary>
    /// Each kind of line in the example, with and without a condition.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow(0, Puzzle11Operation.Add, 48L, Puzzle11Comparison.LessThan, 460L)]
    [DataRow(1, Puzzle11Operation.SubtractFrom, 1538L, null, null)]
    [DataRow(2, Puzzle11Operation.SubtractFrom, 2109L, Puzzle11Comparison.GreaterThan, 1055L)]
    [DataRow(4, Puzzle11Operation.Add, -8L, Puzzle11Comparison.GreaterThan, 1554L)]
    [DataRow(11, Puzzle11Operation.Add, -359L, null, null)]
    public async Task TestParseExample(
        int line,
        Puzzle11Operation operation,
        long operand,
        Puzzle11Comparison? comparison,
        long? limit)
    {
        var program = Puzzle11er.Parse(await ReadInput("puzzle11_1Exampleinput"));

        Assert.AreEqual(12, program.Count);
        Assert.AreEqual(operation, program[line].Operation);
        Assert.AreEqual(operand, program[line].Operand);
        Assert.AreEqual(comparison, program[line].Condition?.Comparison);
        Assert.AreEqual(limit, program[line].Condition?.Limit);
    }

    /// <summary>
    /// Every line of the real input is an instruction <see cref="Puzzle11er.Parse"/> knows.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    public async Task TestParseInput()
    {
        var input = await ReadInput("puzzle11input");

        Assert.AreEqual(input.Split('\n').Count(line => line.Trim().Length > 0), Puzzle11er.Parse(input).Count);
    }

    /// <summary>
    /// The single-instruction examples from the puzzle text.
    /// </summary>
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("acc = acc + -3", 11L, 8L)]
    [DataRow("acc = 93 - acc", 8L, 85L)]
    [DataRow("acc = acc + 10 if acc < 100", 90L, 100L)]
    [DataRow("acc = acc + 10 if acc < 100", 100L, 100L)]
    public void TestExecuteExample(string line, long accumulator, long expected)
    {
        Assert.AreEqual(expected, Puzzle11er.Execute(Puzzle11er.Parse(line)[0], accumulator));
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("puzzle11_1Exampleinput", 3545L)]
    [DataRow("puzzle11input", 8705065L)]
    public async Task Part1(string input, long expected)
    {
        var p = new Puzzle { InputFile = input, Input = await ReadInput(input) };

        new Puzzle11().OnClickPart1(p).ToList();

        Assert.AreEqual(expected, p.Result1, p.DebugInfo1?.ToString());
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    //[DataRow("puzzle11_1Exampleinput", )]
    //[DataRow("puzzle11input", )]
    public async Task Part2(string input, long expected)
    {
        var p = new Puzzle { InputFile = input, Input = await ReadInput(input) };

        new Puzzle11().OnClickPart2(p).ToList();

        Assert.AreEqual(expected, p.Result2, p.DebugInfo2?.ToString());
    }

    private async Task<string> ReadInput(string input)
    {
        using var stream = GetType().Assembly.GetStream($"{input}.txt");
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        return await streamReader.ReadToEndAsync();
    }
}
