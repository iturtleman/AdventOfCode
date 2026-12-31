namespace AdventOfCode2026.Puzzle10;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Frames for the UI's debug view: what the search knows about each robot as it runs. The frames come from the same
/// searches that <see cref="Puzzle10er.Part1"/> and <see cref="Puzzle10er.Part2"/> use.
/// </summary>
public static class Puzzle10Debug
{
    /// <summary>
    /// Robot names on the map. No 'S', which marks a shelter.
    /// </summary>
    private const string Labels = "ABCDEFGHIJKLMNOPQRTUVWXYZabcdefghijklmnopqrstuvwxyz";

    /// <summary>
    /// Part 1 frames, at most <paramref name="framesPerRegion"/> (2 or more) evenly spaced ones per region. Areas
    /// are searched one after another, so one area's robots move while the others are home or waiting.
    /// </summary>
    public static IEnumerable<Puzzle10Frame> Part1Frames(IReadOnlyList<Grid<char>> regions, int framesPerRegion)
    {
        return regions
            .SelectMany((region, index) => Part1RegionFrames(region, framesPerRegion)
                .Select(frame => frame with { Title = $"Region {index + 1} of {regions.Count}" }));
    }

    /// <summary>
    /// Part 2 frames, at most <paramref name="framesPerRegion"/> (2 or more) evenly spaced ones per region. Every
    /// robot follows the same instructions.
    /// </summary>
    public static IEnumerable<Puzzle10Frame> Part2Frames(IReadOnlyList<Grid<char>> regions, int framesPerRegion)
    {
        return regions
            .SelectMany((region, index) => Part2RegionFrames(region, framesPerRegion)
                .Select(frame => frame with { Title = $"Region {index + 1} of {regions.Count}" }));
    }

    private static IEnumerable<Puzzle10Frame> Part1RegionFrames(Grid<char> region, int maxFrames)
    {
        var maze = Puzzle10er.ToMaze(region);
        var searches = Puzzle10er.GetAreasViaFloodFill(maze)
            .Where(area => area.Any(tile => tile.Value.Symbol == Puzzle10er.Robot))
            .Select(area => new
            {
                Steps = Puzzle10er.SearchArea(maze, area).ToList(),
                Distances = BroadcastRobot.NearestShelter(maze, [.. area
                    .Where(tile => tile.Value.Symbol == Puzzle10er.Shelter)]),
            })
            .ToList();
        var steps = searches
            .SelectMany((search, area) => search.Steps
                .Select(step => (Area: area, Step: step)))
            .ToList();

        return Sample(steps, maxFrames)
            .Select(current => new Puzzle10Frame
            {
                Region = region,
                Moves = current.Step.Moves + searches
                    .Take(current.Area)
                    .Sum(search => search.Steps[^1].Moves),
                Estimate = current.Step.Estimate + searches
                    .Skip(current.Area + 1)
                    .Sum(search => search.Steps[0].Estimate),
                Seen = current.Step.Seen,
                Queued = current.Step.Queued,
                Robots = [.. searches
                    .SelectMany((search, area) => StepShown(search.Steps, area, current.Area, current.Step).Positions
                        .Select(position => (
                            Position: position,
                            ToShelter: search.Distances[position],
                            Note: Part1Note(area, current.Area))))
                    .Select((robot, index) => new Puzzle10RobotState
                    {
                        Label = LabelOf(index),
                        Position = robot.Position,
                        ToShelter = robot.ToShelter,
                        Note = robot.Note,
                    })],
            });
    }

    /// <summary>
    /// The step to draw for <paramref name="area"/>: its last if it's solved, its first if it hasn't started.
    /// </summary>
    private static SearchStep StepShown(IReadOnlyList<SearchStep> steps, int area, int currentArea, SearchStep current)
    {
        return area == currentArea
            ? current
            : area < currentArea
                ? steps[^1]
                : steps[0];
    }

    private static string Part1Note(int area, int currentArea)
    {
        return area == currentArea
            ? "searching"
            : area < currentArea
                ? "home"
                : "waiting";
    }

    private static IEnumerable<Puzzle10Frame> Part2RegionFrames(Grid<char> region, int maxFrames)
    {
        var maze = Puzzle10er.ToMaze(region);
        var robots = Puzzle10er.BroadcastRobots(maze);
        var searched = robots
            .DistinctBy(robot => robot.Layout)
            .ToList();
        var steps = Puzzle10er.SearchBroadcast(maze, searched)
            .ToList();

        return Sample(steps, maxFrames)
            .Select(step => new Puzzle10Frame
            {
                Region = region,
                Moves = step.Moves,
                Estimate = step.Estimate,
                Seen = step.Seen,
                Queued = step.Queued,
                Robots = [.. robots
                    .Select((robot, index) => Part2Robot(robot, index, robots, searched, step))],
            });
    }

    /// <summary>
    /// A robot left out of the search has the same layout as one in it, so it's always the same offset from its start.
    /// </summary>
    private static Puzzle10RobotState Part2Robot(
        BroadcastRobot robot,
        int index,
        IReadOnlyList<BroadcastRobot> robots,
        IReadOnlyList<BroadcastRobot> searched,
        SearchStep step)
    {
        var twin = searched
            .Select((other, slot) => (Robot: other, Slot: slot))
            .First(other => other.Robot.Layout == robot.Layout);
        var position = robot.Start + (step.Positions[twin.Slot] - twin.Robot.Start);
        var toShelter = robot.Distances[position];
        var status = toShelter == 0
            ? "on shelter"
            : "moving";
        var twinIndex = robots
            .TakeWhile(other => other.Layout != robot.Layout)
            .Count();

        return new Puzzle10RobotState
        {
            Label = LabelOf(index),
            Position = position,
            ToShelter = toShelter,
            Note = twinIndex == index
                ? status
                : $"{status} (same moves as {LabelOf(twinIndex)})",
        };
    }

    private static char LabelOf(int index) => Labels[index % Labels.Length];

    /// <summary>
    /// At most <paramref name="count"/> evenly spaced items, always with the first and last.
    /// </summary>
    private static IEnumerable<T> Sample<T>(IReadOnlyList<T> items, int count)
    {
        return items.Count <= count
            ? items
            : Enumerable.Range(0, count)
                .Select(index => items[(int)((long)index * (items.Count - 1) / (count - 1))]);
    }
}

/// <summary>
/// One state taken off the search's queue. The search explores many alternatives, so robots can jump between frames.
/// </summary>
public sealed record Puzzle10Frame
{
    public string Title { get; init; } = string.Empty;

    public required Grid<char> Region { get; init; }

    /// <summary>
    /// Instructions used to reach this state.
    /// </summary>
    public required int Moves { get; init; }

    /// <summary>
    /// The fewest instructions that could still be needed.
    /// </summary>
    public required int Estimate { get; init; }

    /// <summary>
    /// Different states the current search has reached so far.
    /// </summary>
    public required int Seen { get; init; }

    /// <summary>
    /// States still waiting in the current search's queue.
    /// </summary>
    public required int Queued { get; init; }

    public required IReadOnlyList<Puzzle10RobotState> Robots { get; init; }

    /// <summary>
    /// The search's numbers, a line per robot, then the map with each robot drawn as its label.
    /// </summary>
    public override string ToString()
    {
        var labels = Robots
            .ToDictionary(robot => robot.Position, robot => robot.Label);
        var map = new Grid<char>(Region
            .Select(tile => tile with
            {
                Value = labels.TryGetValue(tile.Position, out var label)
                    ? label
                    : tile.Value == Puzzle10er.Robot
                        ? Puzzle10er.Path
                        : tile.Value,
            }));

        return string.Join('\n', [
            Title,
            $"Instructions: {Moves} used + at least {Estimate} to go = {Moves + Estimate}",
            $"States: {Seen} seen, {Queued} queued",
            string.Empty,
            "Robot  Position  To shelter  State",
            .. Robots.Select(robot => robot.ToString()),
            string.Empty,
            map.ToString(),
        ]);
    }
}

/// <summary>
/// One robot in a <see cref="Puzzle10Frame"/>.
/// </summary>
public sealed record Puzzle10RobotState
{
    public required char Label { get; init; }

    public required Position<int> Position { get; init; }

    /// <summary>
    /// Steps to the nearest shelter, ignoring other robots.
    /// </summary>
    public required int ToShelter { get; init; }

    public required string Note { get; init; }

    public override string ToString() => $"{Label,-5}  {$"{Position.X},{Position.Y}",-8}  {ToShelter,10}  {Note}";
}
