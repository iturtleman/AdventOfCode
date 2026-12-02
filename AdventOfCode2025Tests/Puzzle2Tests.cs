namespace AdventOfCode2025.Tests.Puzzles;

using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using AdventOfCode.Helpers;
using UI.Components.Layout;
using UI.Components.Pages.Year2025;

[TestClass]
public class Puzzle2Tests
{
    [TestMethod]
    [DataRow("11-22", "11,22")]
    [DataRow("95-115", "99")]
    [DataRow("998-1012", "1010")]
    [DataRow("1188511880-1188511890", "1188511885")]
    [DataRow("222220-222224", "222222")]
    [DataRow("1698522-1698528", "")]
    [DataRow("446443-446449", "446446")]
    [DataRow("38593856-38593862", "38593859")]
    [DataRow("565653-565659", "")]
    [DataRow("824824821-824824827", "")]
    [DataRow("2121212118-2121212124", "")]
    public void GetInvalidPart1(string input, string expectedIds)
    {
        List<long> actual = [.. IdRangeCheckerChecker.GetInvalidIds(
            IdRangeCheckerChecker.ParseLinePart1(input),
            l => IdRangeCheckerChecker.IdIsInvalid(l))];
        var expected = expectedIds.Split([','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(long.Parse).ToArray();
        CollectionAssert.AreEquivalent(expected, actual, JsonSerializer.Serialize(new
        {
            input,
            expected,
            actual,
        }));
    }

    [TestMethod]
    [DataRow("11-22", "11,22")]
    [DataRow("95-115", "99,111")]
    [DataRow("998-1012", "999,1010")]
    [DataRow("1188511880-1188511890", "1188511885")]
    [DataRow("222220-222224", "222222")]
    [DataRow("1698522-1698528", "")]
    [DataRow("446443-446449", "446446")]
    [DataRow("38593856-38593862", "38593859")]
    [DataRow("565653-565659", "565656")]
    [DataRow("824824821-824824827", "824824824")]
    [DataRow("2121212118-2121212124", "2121212121")]
    public void GetInvalidPart2(string input, string expectedIds)
    {
        List<long> actual = [.. IdRangeCheckerChecker.GetInvalidIds(
            IdRangeCheckerChecker.ParseLinePart1(input),
            IdRangeCheckerChecker.Part2)
        ];
        var expected = expectedIds.Split([','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(long.Parse).ToArray();
        CollectionAssert.AreEquivalent(expected, actual, JsonSerializer.Serialize(new
        {
            input,
            expected,
            actual,
        }));
    }

    [TestMethod]
    [DataRow("puzzle02_1Exampleinput.txt", 1227775554)]
    [DataRow("puzzle02input.txt", 22062284697)]
    public async Task Problem(string filename, long expected)
    {
        var file = typeof(IdRangeCheckerChecker).Assembly.GetManifestResourceNames()
            .Where(a => a.Contains(filename, StringComparison.InvariantCultureIgnoreCase))
            .OrderBy(a => a.Replace(filename, string.Empty))
            .ToList()
            .First();
        var input = await typeof(IdRangeCheckerChecker).Assembly.GetManifestResourceStringAsync(file);
        var lines = input.Split(['\r', '\n', ','], StringSplitOptions.RemoveEmptyEntries);
        var idRanges = lines
            .Select(IdRangeCheckerChecker.ParseLinePart1)
            .ToList();
        var actual = idRanges.Select(range => new
        {
            Mine = IdRangeCheckerChecker.GetInvalidIds(range, l => IdRangeCheckerChecker.IdIsInvalid(l)),
            CrossCheck = IdRangeCheckerChecker.GetInvalidIds(range, Part1),
        })
        .ToList();
        // 4053104607 too low
        var context = JsonSerializer.Serialize(actual.Where(a => a.CrossCheck.Sum() != a.Mine.Sum()));
        Assert.AreEqual(idRanges.SelectMany(a => a).Where(Part1).Sum(), actual.SelectMany(a => a.Mine).Sum(), context);
        Assert.AreEqual(expected, actual.SelectMany(a => a.Mine).Sum(), context);
    }

    [TestMethod]
    [DataRow("puzzle02_1Exampleinput.txt", 4174379265)]
    [DataRow("puzzle02input.txt", 46666175279)]
    public async Task ProblemPart2(string filename, long expected)
    {
        var file = typeof(IdRangeCheckerChecker).Assembly.GetManifestResourceNames()
            .Where(a => a.Contains(filename, StringComparison.InvariantCultureIgnoreCase))
            .OrderBy(a => a.Replace(filename, string.Empty))
            .ToList()
            .First();
        var input = await typeof(IdRangeCheckerChecker).Assembly.GetManifestResourceStringAsync(file);
        var lines = input.Split(['\r', '\n', ','], StringSplitOptions.RemoveEmptyEntries);
        var idRanges = lines
            .Select(IdRangeCheckerChecker.ParseLinePart1)
            .ToList();
        var actual = idRanges.Select(range => new
        {
            Mine = IdRangeCheckerChecker.GetInvalidIds(
                range,
                IdRangeCheckerChecker.Part2),
            CrossCheck = IdRangeCheckerChecker.GetInvalidIds(range, Part2),
        })
        .ToList();
        // 4053104607 too low
        var context = JsonSerializer.Serialize(actual.Where(a => a.CrossCheck.Sum() != a.Mine.Sum()));
        Assert.AreEqual(idRanges.SelectMany(a => a).Where(Part2).Sum(), actual.SelectMany(a => a.Mine).Sum(), context);
        Assert.AreEqual(expected, actual.SelectMany(a => a.Mine).Sum(), context);
    }

    private static bool Part1(long num)
    {
        Span<char> span = stackalloc char[20];
        num.TryFormat(span, out var chars);
        var id = span[..chars];

        return IsInvalid(id, parts: 2);
    }

    private static bool Part2(long num)
    {
        Span<char> span = stackalloc char[20];
        num.TryFormat(span, out var chars);
        var id = span[..chars];

        for (var i = 2; i <= id.Length; i++)
        {
            if (IsInvalid(id, parts: i))
            {
                return true;
            }
        }

        return false;
    }
    private static bool IsInvalid(ReadOnlySpan<char> id, int parts)
    {
        if (id.Length % parts != 0)
        {
            return false;
        }

        var partLength = id.Length / parts;
        var partSequence = id[..partLength];

        for (var i = 1; i < parts; i++)
        {
            if (!partSequence.SequenceEqual(id.Slice(start: i * partLength, partLength)))
            {
                return false;
            }
        }

        return true;
    }
}
