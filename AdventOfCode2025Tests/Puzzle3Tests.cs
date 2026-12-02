namespace AdventOfCode2025.Tests.Puzzles;

using System.Diagnostics;
using System.Text;
using System.Text.Json;
using AdventOfCode.Helpers;
using UI.Components.Layout;
using UI.Components.Pages.Year2025;

[TestClass]
public class Puzzle3Tests
{
    [TestMethod]
    [DataRow("987654321111119", 99)]
    [DataRow("987654321111111", 98)]
    [DataRow("811111111111119", 89)]
    [DataRow("234234234234278", 78)]
    [DataRow("818181911112111", 92)]
    public void Multiply(string input, int expected)
    {
        var bank = BatteryBankJolter.BatteryBank.FromJoltReadings(input);
        Assert.AreEqual(expected, bank.HighestPowerOutputPart1, JsonSerializer.Serialize(new
        {
            input,
            expected,
            bank,
        }));
    }

    [TestMethod]
    [DataRow("987654321111119", 99)]
    [DataRow("987654321111111", 98)]
    [DataRow("811111111111119", 89)]
    [DataRow("234234234234278", 78)]
    [DataRow("818181911112111", 92)]
    public void MultiplyPart2Algo(string input, int expected)
    {
        var bank = BatteryBankJolter.BatteryBank.FromJoltReadings(input);
        Assert.AreEqual(expected, bank.HighestPowerOutput(2), JsonSerializer.Serialize(new
        {
            input,
            expected,
            bank,
        }));
    }

    [TestMethod]
    [DataRow("puzzle03_1Exampleinput.txt", 2, 357)]
    [DataRow("puzzle03input.txt", 2, 17432)]
    [DataRow("puzzle03_1Exampleinput.txt", 12, 3121910778619)]
    [DataRow("puzzle03input.txt", 12, 173065202451341)]
    public async Task Problem(string filename, int numDigits, long expected)
    {
        var file = typeof(MapDistanceChecker).Assembly.GetManifestResourceNames()
            .Where(a => a.Contains(filename, StringComparison.InvariantCultureIgnoreCase))
            .OrderBy(a => a.Replace(filename, string.Empty))
            .ToList()
            .First();
        var input = await typeof(MapDistanceChecker).Assembly.GetManifestResourceStringAsync(file);
        var lines = input.Split(['\r', '\n', ','], StringSplitOptions.RemoveEmptyEntries);
        var banks = lines
            .Select(BatteryBankJolter.BatteryBank.FromJoltReadings)
            .ToList();
        var actual = banks.Sum(a => a.HighestPowerOutput(numDigits));
        Assert.AreEqual(expected, actual, JsonSerializer.Serialize(new
        {
            input,
            expected,
            banks,
            actual,
        }));
    }
}
