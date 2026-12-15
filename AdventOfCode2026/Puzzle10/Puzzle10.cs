namespace AdventOfCode2026.Puzzle10;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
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
        return input
            .ReplaceLineEndings("\n")
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(ParseRegion)
            .ToList();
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
        var maze = Maze.Of(region);
        return Areas(maze)
            .Sum(area => MinimumInstructions(maze, area));
    }

    /// <summary>
    /// The fewest moves for the robots in one connected <paramref name="area"/>: an A* search over where all of them
    /// stand at once, one robot step per move.
    /// <para>
    /// A state is the robots' tile indexes, sorted, as a string of <c>char</c>s (robots are interchangeable, and a
    /// string hashes and compares cheaply). The estimate is the cheapest way to send each robot to a different
    /// shelter if they could pass through each other (<see cref="Estimate"/>). It never overestimates, and one move
    /// changes it by at most 1, so the first goal taken off the queue is the cheapest.
    /// </para>
    /// </summary>
    private static long MinimumInstructions(Maze maze, IReadOnlyList<int> area)
    {
        var robots = area
            .Where(tile => maze.Tiles[tile].Value.Symbol == Robot)
            .ToList();
        var shelters = area
            .Where(tile => maze.Tiles[tile].Value.Symbol == Shelter)
            .ToList();
        if (robots.Count == 0)
        {
            return 0;
        }

        if (robots.Count > shelters.Count)
        {
            throw new InvalidOperationException($"{robots.Count} robots but only {shelters.Count} shelters in one area.");
        }

        var distances = shelters
            .Select(shelter => Distances(maze, shelter))
            .ToArray();

        var start = new string([.. robots
            .Select(tile => (char)tile)
            .Order()]);
        var startEstimate = Estimate(start, distances);
        var best = new Dictionary<string, int> { [start] = 0 };
        var queue = new PriorityQueue<(string State, int Moves), (int Total, int Estimate)>();
        queue.Enqueue((start, 0), (startEstimate, startEstimate));

        while (queue.TryDequeue(out var current, out var priority))
        {
            if (current.Moves > best[current.State])
            {
                continue;
            }

            if (priority.Estimate == 0)
            {
                return current.Moves;
            }

            foreach (var robot in Enumerable.Range(0, current.State.Length))
            {
                foreach (var next in maze.Neighbours(current.State[robot])
                    .Where(tile => current.State.Contains((char)tile) == false))
                {
                    var state = Move(current.State, robot, next);
                    var moves = current.Moves + 1;
                    if (best.TryGetValue(state, out var known) && known <= moves)
                    {
                        continue;
                    }

                    best[state] = moves;
                    var estimate = Estimate(state, distances);
                    queue.Enqueue((state, moves), (moves + estimate, estimate));
                }
            }
        }

        throw new InvalidOperationException("The robots can't all reach a shelter.");
    }

    /// <summary>
    /// <paramref name="state"/> with the robot at index <paramref name="robot"/> moved to <paramref name="tile"/>,
    /// sorted again.
    /// </summary>
    private static string Move(string state, int robot, int tile)
    {
        var positions = state.ToCharArray();
        positions[robot] = (char)tile;
        Array.Sort(positions);
        return new string(positions);
    }

    /// <summary>
    /// The fewest moves to give every robot in <paramref name="state"/> its own shelter, ignoring other robots in
    /// the way. <c>cheapest[mask]</c> is the cost of sending the first <c>popcount(mask)</c> robots to the shelters
    /// in <c>mask</c>. 0 exactly when every robot is already on a different shelter.
    /// </summary>
    private static int Estimate(string state, int[][] distances)
    {
        var cheapest = new int[1 << distances.Length];
        Array.Fill(cheapest, int.MaxValue);
        cheapest[0] = 0;
        var result = int.MaxValue;
        foreach (var mask in Enumerable.Range(0, cheapest.Length)
            .Where(mask => cheapest[mask] < int.MaxValue))
        {
            var robot = BitOperations.PopCount((uint)mask);
            if (robot == state.Length)
            {
                result = Math.Min(result, cheapest[mask]);
                continue;
            }

            foreach (var shelter in Enumerable.Range(0, distances.Length)
                .Where(shelter => (mask & (1 << shelter)) == 0))
            {
                var next = mask | (1 << shelter);
                cheapest[next] = Math.Min(cheapest[next], cheapest[mask] + distances[shelter][state[robot]]);
            }
        }

        return result;
    }

    /// <summary>
    /// Steps from <paramref name="from"/> to every tile, ignoring robots; <see cref="int.MaxValue"/> / 2 where
    /// unreachable (halved so adding a few never overflows).
    /// </summary>
    private static int[] Distances(Maze maze, int from)
    {
        var distances = new int[maze.Tiles.Length];
        Array.Fill(distances, int.MaxValue / 2);
        distances[from] = 0;
        var queue = new Queue<int>([from]);
        while (queue.TryDequeue(out var tile))
        {
            foreach (var next in maze.Neighbours(tile)
                .Where(next => distances[next] == int.MaxValue / 2))
            {
                distances[next] = distances[tile] + 1;
                queue.Enqueue(next);
            }
        }

        return distances;
    }

    /// <summary>
    /// The tiles of each connected area robots can walk around.
    /// </summary>
    private static IEnumerable<IReadOnlyList<int>> Areas(Maze maze)
    {
        var seen = new bool[maze.Tiles.Length];
        foreach (var start in Enumerable.Range(0, maze.Tiles.Length)
            .Where(tile => maze.Tiles[tile].Value.Symbol != Crystal))
        {
            if (seen[start])
            {
                continue;
            }

            var area = new List<int>();
            var stack = new Stack<int>([start]);
            seen[start] = true;
            while (stack.TryPop(out var tile))
            {
                area.Add(tile);
                foreach (var next in maze.Neighbours(tile)
                    .Where(next => seen[next] == false))
                {
                    seen[next] = true;
                    stack.Push(next);
                }
            }

            yield return area;
        }
    }

    /// <summary>
    /// The region flattened to indexes <c>y · Width + x</c>.
    /// </summary>
    private record Maze
    {
        public required int Width { get; init; }

        /// <summary>
        /// Every tile of the region, at its index.
        /// </summary>
        public required GridData<int, MazeTile>[] Tiles { get; init; }

        public int Index(Position<int> position) => position.Y * Width + position.X;

        /// <summary>
        /// The indexes of the tiles a robot on <paramref name="tile"/> can step to.
        /// </summary>
        public IEnumerable<int> Neighbours(int tile)
        {
            return Tiles[tile].Value.ValidPaths
                .Select(direction => Index(Tiles[tile].Position + direction.ToPosition()));
        }

        public static Maze Of(Grid<char> region)
        {
            var width = region.Cols;

            return new Maze
            {
                Width = width,
                Tiles = [.. region.Values
                    .OrderBy(tile => tile.Position.Y * width + tile.Position.X)
                    .Select(tile => new GridData<int, MazeTile>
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
                    })],
            };
        }

        /// <summary>
        /// Whether <paramref name="position"/> is on the region and not a crystal.
        /// </summary>
        private static bool IsWalkable(Grid<char> region, Position<int> position)
            => region.InBounds(position) && region[position].Value != Crystal;
    }

    /// <summary>
    /// One tile of a <see cref="Maze"/>: what's drawn there, and the ways a robot standing on it can step.
    /// </summary>
    private record MazeTile
    {
        /// <summary>
        /// The map character: <see cref="Path"/>, <see cref="Crystal"/>, <see cref="Robot"/> or
        /// <see cref="Shelter"/>.
        /// </summary>
        public required char Symbol { get; init; }

        /// <summary>
        /// The directions whose neighbour is on the region and not a crystal. Empty on a crystal.
        /// </summary>
        public required IReadOnlyList<GridDirections> ValidPaths { get; init; }
    }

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
    /// TODO: part 2 rules.
    /// </summary>
    public static Puzzle10Result Part2(IReadOnlyList<Grid<char>> regions)
    {
        return new Puzzle10Result
        {
            Answer = 0,
            Instructions = [],
        };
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
