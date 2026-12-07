using AdventOfCode.Helpers;

namespace AdventOfCode2026.Tests.Helpers;

[TestClass]
public class PositionTests
{
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("10606,13707", 10606, 13707, 0)]
    [DataRow("+17,-161", 17, -161, 0)]
    [DataRow("+0,-0", 0, 0, 0)]
    [DataRow(" 1, 2 ", 1, 2, 0)]
    [DataRow("1,2,3", 1, 2, 3)]
    public void TestParse(string text, int x, int y, int z)
    {
        Assert.AreEqual(new Position<int>(x, y, z), Position<int>.Parse(text));
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow("1")]
    [DataRow("1,2,3,4")]
    public void TestParseRejectsWrongPartCount(string text)
    {
        Assert.ThrowsException<FormatException>(() => Position<int>.Parse(text));
    }
}
