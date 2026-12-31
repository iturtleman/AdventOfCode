namespace AdventOfCode2026.Puzzle10;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.Json;

public static class Puzzle10er
{
    /// <summary>
    /// A tile robots may move along.
    /// </summary>
    public const char Path = '.';

    /// <summary>
    /// A tile robots must never move onto.
    /// </summary>
    public const char Crystal = '#';

    /// <summary>
    /// A robot's starting position; the tile under it is a path.
    /// </summary>
    public const char Robot = '@';

    /// <summary>
    /// A shielded shelter; each robot must end on its own one.
    /// </summary>
    public const char Shelter = 'S';

    /// <summary>
    /// One grid per region; regions are separated by blank lines. In each, (0,0) is the top-left, X grows right and
    /// Y grows down.
    /// </summary>
    public static IReadOnlyList<Grid<char>> Parse(string input)
    {
        return [.. input
            .ReplaceLineEndings("\n")
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(ParseRegion)];
    }

    private static Grid<char> ParseRegion(string region)
    {
        return new Grid<char>(region
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .SelectMany((line, y) => line.Select((value, x) => new GridData<char>
            {
                Position = new Position<int>(x, y),
                Value = value,
            })));
    }

    /// <summary>
    /// The fewest single-robot moves (up, down, left or right) that put every robot in the region on its own
    /// shelter. Robots only stand on paths or shelters, and never two on one tile at the same time.
    /// <para>
    /// Robots in separate connected areas can't meet, so each area is solved on its own and the counts added.
    /// </para>
    /// </summary>
    public static long MinimumInstructions(Grid<char> region)
    {
        var maze = ToMaze(region);
        return GetAreasViaFloodFill(maze)
            .Sum(area => SearchArea(maze, area).LastOrDefault()?.Moves ?? 0);
    }

    /// <summary>
    /// Every state taken off the queue while finding the fewest moves for the robots in one connected
    /// <paramref name="area"/>; the last is the answer (none if the area has no robots). An A* search over where all of them
    /// stand at once (<see cref="RobotManager"/>), one robot step per move.
    /// <para>
    /// The estimate is the cheapest way to send each robot to a different shelter if they could pass through each
    /// other (<see cref="EstimateBestDistanceToShelter"/>). It never overestimates, and one move changes it by at most 1, so the first
    /// goal taken off the queue is the cheapest.
    /// </para>
    /// </summary>
    /// <param name="maze">The maze with <see cref="MazeTile"/>s, so each tile knows which ways a robot can step.</param>
    /// <param name="area">The tiles of one connected area robots can walk around.</param>
    internal static IEnumerable<SearchStep> SearchArea(Grid<int, MazeTile> maze, IReadOnlyList<GridData<int, MazeTile>> area)
    {
        var robots = area
            .Where(tile => tile.Value.Symbol == Robot)
            .ToList();
        var shelters = area
            .Where(tile => tile.Value.Symbol == Shelter)
            .ToList();
        if (robots.Count == 0)
        {
            yield break;
        }

        if (robots.Count > shelters.Count)
        {
            throw new InvalidOperationException($"{robots.Count} robots but only {shelters.Count} shelters in one area.");
        }

        var distances = shelters
            .Select(shelter => GetGridDistancesToShelters(maze, shelter))
            .ToList();

        var start = RobotManager.Of(robots.Select(tile => tile.Position));
        var startEstimate = EstimateBestDistanceToShelter(start, distances);
        var best = new Dictionary<RobotManager, int> { [start] = 0 };
        var queue = new PriorityQueue<(RobotManager State, int Moves), (int Total, int Estimate)>();
        queue.Enqueue((start, 0), (startEstimate, startEstimate));

        while (queue.TryDequeue(out var current, out var priority))
        {
            if (current.Moves > best[current.State])
            {
                continue;
            }

            yield return new SearchStep
            {
                Positions = current.State.Positions,
                Moves = current.Moves,
                Estimate = priority.Estimate,
                Seen = best.Count,
                Queued = queue.Count,
            };

            if (priority.Estimate == 0)
            {
                yield break;
            }

            foreach (var robot in current.State.Positions)
            {
                foreach (var next in maze[robot].Neighbours()
                    .Where(position => !current.State.Positions.Contains(position)))
                {
                    var state = current.State.Move(robot, next);
                    var moves = current.Moves + 1;
                    if (best.TryGetValue(state, out var known) && known <= moves)
                    {
                        continue;
                    }

                    best[state] = moves;
                    var estimate = EstimateBestDistanceToShelter(state, distances);
                    queue.Enqueue((state, moves), (moves + estimate, estimate));
                }
            }
        }

        throw new InvalidOperationException("The robots can't all reach a shelter.");
    }

    /// <summary>
    /// The fewest moves to give every robot in <paramref name="state"/> its own shelter, ignoring other robots in
    /// the way. <c>cheapest[mask]</c> is the cost of sending the first <c>popcount(mask)</c> robots to the shelters
    /// in <c>mask</c>. 0 exactly when every robot is already on a different shelter.
    /// </summary>
    private static int EstimateBestDistanceToShelter(RobotManager state, IReadOnlyList<IReadOnlyDictionary<Position<int>, int>> distances)
    {
        var cheapest = new int[1 << distances.Count];
        Array.Fill(cheapest, int.MaxValue);
        cheapest[0] = 0;
        var result = int.MaxValue;

        // for each combination of shelters, the cheapest way to send the robots to a distinct home
        foreach (var mask in Enumerable.Range(0, cheapest.Length)
            .Where(mask => cheapest[mask] < int.MaxValue))
        {
            // for each robit estimate the cost to a shelter
            var robot = BitOperations.PopCount((uint)mask);

            // exit conditon if the robot id is the last one
            if (robot == state.Positions.Count)
            {
                // take the best result we have for this robit
                result = Math.Min(result, cheapest[mask]);
                continue;
            }

            // update costs to each shelter, ignoring other robots in the way
            foreach (var shelter in Enumerable.Range(0, distances.Count)
                .Where(shelter => (mask & (1 << shelter)) == 0))
            {
                var next = mask | (1 << shelter);
                cheapest[next] = Math.Min(cheapest[next], cheapest[mask] + distances[shelter][state.Positions[robot]]);
            }
        }

        return result;
    }

    /// <summary>
    /// Steps from <paramref name="from"/> to every tile it can reach, ignoring robots.
    /// </summary>
    private static IReadOnlyDictionary<Position<int>, int> GetGridDistancesToShelters(Grid<int, MazeTile> maze, GridData<int, MazeTile> from)
    {
        var distances = new Dictionary<Position<int>, int> { [from.Position] = 0 };
        var queue = new Queue<GridData<int, MazeTile>>([from]);
        while (queue.TryDequeue(out var tile))
        {
            foreach (var next in tile.Neighbours()
                .Where(next => !distances.ContainsKey(next)))
            {
                distances[next] = distances[tile.Position] + 1;
                queue.Enqueue(maze[next]);
            }
        }

        return distances;
    }

    /// <summary>
    /// The tiles of each connected area robots can walk around.
    /// </summary>
    internal static IEnumerable<IReadOnlyList<GridData<int, MazeTile>>> GetAreasViaFloodFill(Grid<int, MazeTile> maze)
    {
        var seen = new HashSet<Position<int>>();
        foreach (var start in maze.Values
            .Where(tile => tile.Value.Symbol != Crystal))
        {
            if (seen.Contains(start.Position))
            {
                continue;
            }

            var area = new List<GridData<int, MazeTile>>();
            var stack = new Stack<GridData<int, MazeTile>>([start]);
            seen.Add(start.Position);
            while (stack.TryPop(out var tile))
            {
                area.Add(tile);
                foreach (var next in tile.Neighbours()
                    .Where(next => !seen.Contains(next)))
                {
                    seen.Add(next);
                    stack.Push(maze[next]);
                }
            }

            yield return area;
        }
    }

    /// <summary>
    /// <paramref name="region"/> with every tile a <see cref="MazeTile"/>, so it knows which ways a robot can step.
    /// </summary>
    internal static Grid<int, MazeTile> ToMaze(Grid<char> region)
    {
        return new Grid<int, MazeTile>(region.Select(tile => new GridData<int, MazeTile>
        {
            Position = tile.Position,
            Value = new MazeTile
            {
                Symbol = tile.Value,
                ValidPaths = tile.Value == Crystal
                    ? []
                    : [.. GridDirectionsExtensions.All
                        .Where(direction => IsWalkable(region, tile.Position + direction.ToPosition()))],
            },
        }));
    }

    /// <summary>
    /// The positions a robot on <paramref name="tile"/> can step to.
    /// </summary>
    private static IEnumerable<Position<int>> Neighbours(this GridData<int, MazeTile> tile)
    {
        return tile.Value.ValidPaths
            .Select(direction => tile.Position + direction.ToPosition());
    }

    /// <summary>
    /// Whether <paramref name="position"/> is on the region and not a crystal.
    /// </summary>
    private static bool IsWalkable(Grid<char> region, Position<int> position)
        => region.InBounds(position) && region[position].Value != Crystal;


    /// <summary>
    /// The product of every region's <see cref="MinimumInstructions"/>.
    /// </summary>
    public static Puzzle10Result Part1(IReadOnlyList<Grid<char>> regions)
    {
        var instructions = regions
            .Select(MinimumInstructions)
            .ToList();

        return new Puzzle10Result
        {
            Answer = instructions.Aggregate(1L, (product, count) => product * count),
            Instructions = instructions,
        };
    }

    /// <summary>
    /// The product of every region's <see cref="BroadcastInstructions"/>.
    /// </summary>
    public static Puzzle10Result Part2(IReadOnlyList<Grid<char>> regions)
    {
        var instructions = regions
            .Select(BroadcastInstructions)
            .ToList();

        return new Puzzle10Result
        {
            Answer = instructions.Aggregate(1L, (product, count) => product * count),
            Instructions = instructions,
        };
    }

    /// <summary>
    /// The fewest broadcast instructions that leave every robot in the region on a shelter at the same moment. Each
    /// instruction (up, down, left or right) moves every robot that can step that way; the rest stay put.
    /// <para>
    /// Every robot must be alone in its own connected area, so robots never block each other. Robots whose areas
    /// look the same from where they start (<see cref="BroadcastRobot.Layout"/>) always move alike, so only one of
    /// each is kept.
    /// </para>
    /// </summary>
    public static long BroadcastInstructions(Grid<char> region)
    {
        var maze = ToMaze(region);
        var robots = BroadcastRobots(maze)
            .DistinctBy(robot => robot.Layout)
            .ToList();

        return SearchBroadcast(maze, robots)
            .Last()
            .Moves;
    }

    /// <summary>
    /// Every robot in the maze with its own area, including ones that share a <see cref="BroadcastRobot.Layout"/>.
    /// </summary>
    internal static IReadOnlyList<BroadcastRobot> BroadcastRobots(Grid<int, MazeTile> maze)
    {
        return [.. GetAreasViaFloodFill(maze)
            .Where(area => area.Any(tile => tile.Value.Symbol == Robot))
            .Select(area => BroadcastRobot.Of(maze, area))];
    }

    /// <summary>
    /// Every state taken off the queue while finding the fewest broadcast instructions; the last is the answer. An A*
    /// search over where all <paramref name="robots"/> stand at once, one broadcast instruction per move.
    /// <para>
    /// The estimate is the furthest any one robot is from its shelter. Every robot needs at least that many
    /// instructions, and one instruction moves each robot at most one step, so the estimate changes by at most 1 and
    /// the first goal taken off the queue is the cheapest.
    /// </para>
    /// </summary>
    internal static IEnumerable<SearchStep> SearchBroadcast(Grid<int, MazeTile> maze, IReadOnlyList<BroadcastRobot> robots)
    {
        var start = new RobotPositions
        {
            Positions = [.. robots
                .Select(robot => robot.Start)],
        };
        var startEstimate = EstimateFurthestFromShelter(start, robots);
        var best = new Dictionary<RobotPositions, int> { [start] = 0 };
        var queue = new PriorityQueue<(RobotPositions State, int Moves), (int Total, int Estimate)>();
        queue.Enqueue((start, 0), (startEstimate, startEstimate));

        while (queue.TryDequeue(out var current, out var priority))
        {
            if (current.Moves > best[current.State])
            {
                continue;
            }

            yield return new SearchStep
            {
                Positions = current.State.Positions,
                Moves = current.Moves,
                Estimate = priority.Estimate,
                Seen = best.Count,
                Queued = queue.Count,
            };

            if (priority.Estimate == 0)
            {
                yield break;
            }

            foreach (var direction in GridDirectionsExtensions.All)
            {
                var state = new RobotPositions
                {
                    Positions = [.. current.State.Positions
                        .Select(position => maze[position].Value.ValidPaths.Contains(direction)
                            ? position + direction.ToPosition()
                            : position)],
                };
                var moves = current.Moves + 1;
                if (best.TryGetValue(state, out var known) && known <= moves)
                {
                    continue;
                }

                best[state] = moves;
                var estimate = EstimateFurthestFromShelter(state, robots);
                queue.Enqueue((state, moves), (moves + estimate, estimate));
            }
        }

        throw new InvalidOperationException("No instructions put every robot on a shelter at once.");
    }

    /// <summary>
    /// The most steps any robot in <paramref name="state"/> still is from a shelter. 0 exactly when all are on one.
    /// </summary>
    private static int EstimateFurthestFromShelter(RobotPositions state, IReadOnlyList<BroadcastRobot> robots)
    {
        return state.Positions
            .Select((position, robot) => robots[robot].Distances[position])
            .Max();
    }
}

/// <summary>
/// Answer for one part, plus whatever context is useful in the UI's debug view and test failure messages.
/// </summary>
public record Puzzle10Result
{
    public required long Answer { get; init; }

    /// <summary>
    /// The fewest instructions for each region, in input order.
    /// </summary>
    public required IReadOnlyList<long> Instructions { get; init; }

    public override string ToString() => JsonSerializer.Serialize(new { Answer, Instructions });
}


/// <summary>
/// What one tile of the maze holds: its map character, and the ways a robot standing on it can step.
/// </summary>
internal sealed record MazeTile
{
    /// <summary>
    /// The map character: <see cref="Puzzle10er.Path"/>, <see cref="Puzzle10er.Crystal"/>,
    /// <see cref="Puzzle10er.Robot"/> or <see cref="Puzzle10er.Shelter"/>.
    /// </summary>
    public required char Symbol { get; init; }

    /// <summary>
    /// The directions whose neighbour is on the region and not a crystal. Empty on a crystal.
    /// </summary>
    public required IReadOnlyList<GridDirections> ValidPaths { get; init; }
}

/// <summary>
/// One state taken off a search's queue.
/// </summary>
internal sealed record SearchStep
{
    /// <summary>
    /// Where each robot in the search stands.
    /// </summary>
    public required IReadOnlyList<Position<int>> Positions { get; init; }

    /// <summary>
    /// Instructions used to reach this state.
    /// </summary>
    public required int Moves { get; init; }

    /// <summary>
    /// The fewest instructions that could still be needed. 0 when every robot is on a shelter.
    /// </summary>
    public required int Estimate { get; init; }

    /// <summary>
    /// Different states reached so far.
    /// </summary>
    public required int Seen { get; init; }

    /// <summary>
    /// States still waiting in the queue.
    /// </summary>
    public required int Queued { get; init; }
}

/// <summary>
/// One robot in broadcast mode, alone in its connected area.
/// </summary>
internal sealed record BroadcastRobot
{
    public required Position<int> Start { get; init; }

    /// <summary>
    /// Steps from every tile of the robot's area to the nearest shelter in it.
    /// </summary>
    public required IReadOnlyDictionary<Position<int>, int> Distances { get; init; }

    /// <summary>
    /// The area as seen from <see cref="Start"/>: tiles numbered in the order a breadth-first walk from the start
    /// reaches them (directions in <see cref="GridDirectionsExtensions.All"/> order), each written as whether it's a
    /// shelter and where each direction leads. Two robots with the same layout move alike under any instructions.
    /// </summary>
    public required string Layout { get; init; }

    public static BroadcastRobot Of(Grid<int, MazeTile> maze, IReadOnlyList<GridData<int, MazeTile>> area)
    {
        var robots = area
            .Where(tile => tile.Value.Symbol == Puzzle10er.Robot)
            .ToList();
        var shelters = area
            .Where(tile => tile.Value.Symbol == Puzzle10er.Shelter)
            .ToList();
        if (robots.Count > 1 || shelters.Count == 0)
        {
            throw new InvalidOperationException(
                $"Broadcast mode expects each robot alone in an area with a shelter; found {robots.Count} robots and {shelters.Count} shelters.");
        }

        return new BroadcastRobot
        {
            Start = robots[0].Position,
            Distances = NearestShelter(maze, shelters),
            Layout = LayoutFrom(maze, robots[0].Position),
        };
    }

    /// <summary>
    /// Steps from every tile reachable from <paramref name="shelters"/> to the nearest of them.
    /// </summary>
    internal static IReadOnlyDictionary<Position<int>, int> NearestShelter(
        Grid<int, MazeTile> maze,
        IReadOnlyList<GridData<int, MazeTile>> shelters)
    {
        var distances = shelters.ToDictionary(shelter => shelter.Position, _ => 0);
        var queue = new Queue<Position<int>>(shelters
            .Select(shelter => shelter.Position));
        while (queue.TryDequeue(out var position))
        {
            foreach (var next in maze[position].Value.ValidPaths
                .Select(direction => position + direction.ToPosition())
                .Where(next => !distances.ContainsKey(next)))
            {
                distances[next] = distances[position] + 1;
                queue.Enqueue(next);
            }
        }

        return distances;
    }

    private static string LayoutFrom(Grid<int, MazeTile> maze, Position<int> start)
    {
        var order = new Dictionary<Position<int>, int> { [start] = 0 };
        var queue = new Queue<Position<int>>([start]);
        var layout = new StringBuilder();
        while (queue.TryDequeue(out var position))
        {
            var tile = maze[position].Value;
            layout.Append(tile.Symbol == Puzzle10er.Shelter
                ? 'S'
                : '.');
            foreach (var direction in GridDirectionsExtensions.All)
            {
                if (tile.ValidPaths.Contains(direction))
                {
                    var next = position + direction.ToPosition();
                    if (order.TryAdd(next, order.Count))
                    {
                        queue.Enqueue(next);
                    }

                    layout.Append(order[next]).Append(',');
                }
                else
                {
                    layout.Append("-,");
                }
            }
        }

        return layout.ToString();
    }
}

/// <summary>
/// Where each robot stands, in a fixed robot order. Equal when every position is.
/// </summary>
internal sealed record RobotPositions
{
    public required IReadOnlyList<Position<int>> Positions { get; init; }

    public bool Equals(RobotPositions? other) => other is not null && Positions.SequenceEqual(other.Positions);

    public override int GetHashCode()
    {
        return Positions
            .Aggregate(0, (hash, position) => HashCode.Combine(hash, position));
    }
}

/// <summary>
/// Where every robot in an area stands, sorted (robots are interchangeable)
/// </summary>
internal sealed record RobotManager
{
    public required IReadOnlyList<Position<int>> Positions { get; init; }

    public static RobotManager Of(IEnumerable<Position<int>> positions)
    {
        return new RobotManager
        {
            Positions = [.. positions.Order()],
        };
    }

    /// <summary>
    /// This formation with the robot at <paramref name="from"/> moved to <paramref name="to"/>.
    /// </summary>
    public RobotManager Move(Position<int> from, Position<int> to)
    {
        return Of(Positions
            .Select(position => position == from
                ? to
                : position));
    }

    public bool Equals(RobotManager? other) => other is not null && Positions.SequenceEqual(other.Positions);

    public override int GetHashCode()
    {
        return Positions
            .Aggregate(0, (hash, position) => HashCode.Combine(hash, position));
    }
}