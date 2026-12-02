using AdventOfCode2025.Helpers;

namespace AdventOfCode2025.Tests.Helpers;

using Range = Range<long>;

[TestClass]
public class RangeTests
{
    [TestMethod]
    [DataRow(true, 1, 2, 1, 2)]/* range is the same*/
    [DataRow(true, 1, 3, 1, 2)]/* lower range same upper lower*/
    [DataRow(false, 1, 2, 0, 2)]/* upper range same lower lower*/
    [DataRow(true, 1, 4, 2, 3)]/* fully contained*/
    [DataRow(false, 1, 3, 1, 4)]/* lower range same upper greater */
    [DataRow(true, 1, 4, 2, 4)]/* upper range same lower greater */
    [DataRow(false, 1, 3, 0, 4)]/* other contains me */
    public void TestContainsAllOf(bool expected, long range1Start, long range1End, long range2Start, long range2End)
    {
        var range1 = new Range(range1Start, range1End);
        var range2 = new Range(range2Start, range2End);
        Assert.AreEqual(expected, range1.Contains(range2));
    }

    [TestMethod]
    [DataRow(true, 1, 2, 1, 2)]/* range is the same*/
    [DataRow(true, 1, 3, 1, 2)]/* lower range same upper lower*/
    [DataRow(true, 1, 2, 0, 2)]/* upper range same lower lower*/
    [DataRow(true, 1, 4, 2, 3)]/* fully contained*/
    [DataRow(true, 1, 3, 1, 4)]/* lower range same upper greater */
    [DataRow(true, 1, 4, 2, 4)]/* upper range same upper greater */
    [DataRow(true, 1, 3, 0, 4)]/* other contains me */
    [DataRow(false, 1, 3, 4, 5)]/* beside rhs bigger */
    [DataRow(false, 4, 5, -1, 2)]/* beside lhs bigger */
    public void TestIntersects(bool expected, long range1Start, long range1End, long range2Start, long range2End)
    {
        var range1 = new Range(range1Start, range1End);
        var range2 = new Range(range2Start, range2End);
        Assert.AreEqual(expected, range1.Intersects(range2));
    }

    [TestMethod]
    [DataRow(1, 2, 1, 2, 1, 2)]/* range is the same*/
    [DataRow(1, 3, 1, 2, 1, 2)]/* lower range same upper lower*/
    [DataRow(1, 2, 0, 2, 1, 2)]/* upper range same lower lower*/
    [DataRow(1, 4, 2, 3, 2, 3)]/* fully contained*/
    [DataRow(1, 3, 1, 4, 1, 3)]/* lower range same upper greater */
    [DataRow(1, 4, 2, 4, 2, 4)]/* upper range same upper greater */
    [DataRow(1, 3, 0, 4, 1, 3)]/* other contains me */
    [DataRow(1, 3, 4, 5)]/* beside rhs bigger */
    [DataRow(4, 5, -1, 2)]/* beside lhs bigger */
    public void TestIntersect(long range1Start, long range1End, long range2Start, long range2End, params long[] expectedInput)
    {
        var expected = expectedInput.Chunk(2)
            .Select(c => (Range?)new Range(c.First(), c.Last()))
            .SingleOrDefault();
        var range1 = new Range(range1Start, range1End);
        var range2 = new Range(range2Start, range2End);
        Assert.That.AreEqualByJson(expected, range1.Intersection(range2));
    }

    [TestMethod]
    [DataRow(1, 2, 1, 2, 1, 2)]/* range is the same*/
    [DataRow(1, 3, 1, 2, 1, 2, 3, 3)]/* lower range same upper lower*/
    [DataRow(1, 2, 0, 2, 1, 2)]/* upper range same lower lower*/
    [DataRow(1, 4, 2, 3, 1, 1, 2, 3, 4, 4)]/* fully contained*/
    [DataRow(1, 3, 1, 4, 1, 3)]/* lower range same upper greater */
    [DataRow(1, 4, 2, 4, 1, 1, 2, 4)]/* upper range same upper greater */
    [DataRow(1, 3, 0, 4, 1, 3)]/* other contains me */
    [DataRow(1, 3, 4, 5, 1, 3)]/* beside rhs bigger */
    [DataRow(4, 5, -1, 2, 4, 5)]/* beside lhs bigger */
    public void TestBreakOn(long range1Start, long range1End, long range2Start, long range2End, params long[] expectedInput)
    {
        var expected = expectedInput.Chunk(2)
            .Select(c => (Range?)new Range(c.First(), c.Last()))
            .ToList();
        var range1 = new Range(range1Start, range1End);
        var range2 = new Range(range2Start, range2End);
        Assert.That.AreEqualByJson(expected, range1.BreakOn(range2));
    }
}
