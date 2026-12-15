namespace AdventOfCode2026.Puzzle5;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

public static partial class Puzzle05er
{
    /// <summary>
    /// Most buttons the Elves will press for part 1.
    /// </summary>
    public const int MaxPresses = 3;

    /// <summary>
    /// Part 2's screen shows at most four digits.
    /// </summary>
    public const long MaxDisplay = 9999;

    /// <summary>
    /// The microwave's buttons, e.g. <c>[9] [*9] [/2] [1->9] [oct] [bksp]</c>.
    /// </summary>
    public static IReadOnlyList<FancyMicrowaveButton> Parse(string input) => ParseButtons(input);

    /// <summary>
    /// The buttons in text like <c>[9][*9][1->9]</c>; anything outside brackets is ignored.
    /// </summary>
    public static IReadOnlyList<FancyMicrowaveButton> ParseButtons(string text)
    {
        return ButtonPattern()
            .Matches(text)
            .Select(match => FancyMicrowaveButton.Parse(match.Groups[1].Value))
            .ToList();
    }

    /// <summary>
    /// Press each button in turn, starting from 0.
    /// </summary>
    public static long Run(IEnumerable<FancyMicrowaveButton> buttons) => buttons.Aggregate(0L, (value, button) => button.Press(value));

    /// <summary>
    /// Every value reachable from 0 in at most <paramref name="maxPresses"/> presses, each with one shortest
    /// way to reach it. Stops early once a round reaches nothing new.
    /// </summary>
    /// <param name="maxValue">a press that would go above this does nothing (the screen's limit)</param>
    public static IReadOnlyDictionary<long, IReadOnlyList<FancyMicrowaveButton>> Reachable(
        IReadOnlyList<FancyMicrowaveButton> buttons,
        int maxPresses,
        long maxValue = long.MaxValue)
    {
        return Rounds(buttons, maxValue)
            .TakeWhile((round, presses) => presses <= maxPresses && round.Count > 0)
            .SelectMany(round => round)
            .ToDictionary();
    }

    /// <summary>
    /// Breadth-first rounds: round n holds the values first reached in exactly n presses (round 0 is just 0),
    /// each with the buttons that reached it. Each round presses every button on the previous round's values and
    /// keeps only values never seen before, so once a round is empty every later one is too.
    /// </summary>
    private static IEnumerable<IReadOnlyDictionary<long, IReadOnlyList<FancyMicrowaveButton>>> Rounds(IReadOnlyList<FancyMicrowaveButton> buttons, long maxValue)
    {
        var round = (IReadOnlyDictionary<long, IReadOnlyList<FancyMicrowaveButton>>)new Dictionary<long, IReadOnlyList<FancyMicrowaveButton>> { [0] = [] };
        var seen = new HashSet<long> { 0 };
        while (true)
        {
            yield return round;
            round = round
                .SelectMany(entry => buttons.Select(button => KeyValuePair.Create<long, IReadOnlyList<FancyMicrowaveButton>>(
                    button.Press(entry.Key, maxValue),
                    [.. entry.Value, button])))
                .ExceptBy(seen, entry => entry.Key)
                .ToDictionary();
            seen.UnionWith(round.Keys);
        }
    }

    /// <summary>
    /// Sum of every distinct value reachable in at most <see cref="MaxPresses"/> presses.
    /// </summary>
    public static Puzzle05Result Part1(IReadOnlyList<FancyMicrowaveButton> buttons)
    {
        var reachable = Reachable(buttons, MaxPresses);
        return new Puzzle05Result
        {
            Answer = reachable.Keys.Sum(),
            Buttons = buttons,
            Reachable = reachable,
        };
    }

    /// <summary>
    /// Sum of every distinct value reachable in any number of presses, on a screen that shows at most
    /// <see cref="MaxDisplay"/>.
    /// </summary>
    public static Puzzle05Result Part2(IReadOnlyList<FancyMicrowaveButton> buttons)
    {
        var reachable = Reachable(buttons, int.MaxValue, MaxDisplay);
        return new Puzzle05Result
        {
            Answer = reachable.Keys.Sum(),
            Buttons = buttons,
            Reachable = reachable,
        };
    }

    [GeneratedRegex(@"\[([^\]]+)\]")]
    private static partial Regex ButtonPattern();
}

/// <summary>
/// Answer for one part, plus whatever context is useful in the UI's debug view and test failure messages.
/// </summary>
public record Puzzle05Result
{
    /// <summary>
    /// The puzzle answer.
    /// </summary>
    public required long Answer { get; init; }

    /// <summary>
    /// The microwave's buttons.
    /// </summary>
    public required IReadOnlyList<FancyMicrowaveButton> Buttons { get; init; }

    /// <summary>
    /// Each reachable value and one shortest way to reach it.
    /// </summary>
    public required IReadOnlyDictionary<long, IReadOnlyList<FancyMicrowaveButton>> Reachable { get; init; }

    public override string ToString()
    {
        return JsonSerializer.Serialize(new
        {
            Answer,
            Buttons = Buttons.Select(button => button.ToString()),
            Reachable = Reachable
                .OrderBy(entry => entry.Key)
                .Select(entry => $"{entry.Key}: {string.Concat(entry.Value)}"),
        });
    }
}
