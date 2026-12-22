using AdventOfCode.Helpers;

namespace AdventOfCode2026.Tests.Helpers;

[TestClass]
public class RationalTests
{
    [TestMethod]
    [Timeout(30 * 1000)]
    [DataRow(2, 4, "1/2")]
    [DataRow(-2, 4, "-1/2")]
    [DataRow(2, -4, "-1/2")]
    [DataRow(-6, -3, "2")]
    [DataRow(0, 5, "0")]
    public void TestOfReduces(long numerator, long denominator, string expected)
    {
        Assert.AreEqual(expected, Rational.Of(numerator, denominator).ToString());
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    public void TestArithmetic()
    {
        var half = Rational.Of(1, 2);
        var third = Rational.Of(1, 3);

        Assert.AreEqual(Rational.Of(5, 6), half + third);
        Assert.AreEqual(Rational.Of(1, 6), half - third);
        Assert.AreEqual(Rational.Of(1, 6), half * third);
        Assert.AreEqual(Rational.Of(3, 2), half / third);
        Assert.AreEqual(Rational.One, half + half);
        Assert.IsTrue((half + half).IsInteger);
        Assert.IsTrue((half - half).IsZero);
    }

    [TestMethod]
    [Timeout(30 * 1000)]
    public void TestDivideByZero()
    {
        Assert.ThrowsException<DivideByZeroException>(() => Rational.One / Rational.Zero);
    }
}
