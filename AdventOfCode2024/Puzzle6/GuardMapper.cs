namespace AdventOfCode2024;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

using VisitedValueType = Dictionary<GuardMoveVector, int>;

public class GuardMapper
{
    public Func<bool> Debug { get; set; } = () => false;
    public enum GuardFacing
    {
        Up = 0,
        Right,
        Down,
        Left,
    }
    public static GuardFacing[] FacingDirOrder = [GuardFacing.Up, GuardFacing.Right, GuardFacing.Down, GuardFacing.Left];
    public const string FacingPreValue = "^>v<";
    public const char VisitedMarker = 'X';
    public const char BlockMarker = 'O';
    public const char Obstacle = '#';
    public const char Space = '.';
    public static HashSet<char> ToClear = [VisitedMarker, BlockMarker];
    public static HashSet<char> ValidSpaces = [VisitedMarker, Space, BlockMarker];
    public static HashSet<char> ValidLoopSpaces = [VisitedMarker, Space,];

    public static IReadOnlyDictionary<GuardFacing, Position<int>> GuardMap = new Dictionary<GuardFacing, Position<int>>
    {
        { GuardFacing.Up, new Position<int>(0,-1) },
        { GuardFacing.Right, new Position<int>(1,0)  },
        { GuardFacing.Down, new Position<int>(0,1)  },
        { GuardFacing.Left, new Position<int>(-1,0) },
    };

    public Grid<char> Grid { get; }
    public int StepsTaken1 { get; private set; }
    public int StepsTaken2 { get; private set; }

    public GuardMapper(string input)
    {
        Grid = new Grid<char>(input
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .SelectMany((line, y) =>
                line.Select((a, x) =>
                    new GridData<char>
                    {
                        Position = new Position<int>(x, y),
                        Value = a,
                    }
                )
            )
        );
    }

    internal static void MarkVisited(
        Grid<char> grid,
        GuardMoveVector guard,
        ConcurrentDictionary<Position<int>, VisitedValueType> visited,
        HashSet<GuardMoveVector> blockSpot,
        bool part2,
        int permutation,
        bool finalNode = false,
        bool isInfinite = false)
    {
        if (grid[guard.Position].Value != BlockMarker)
            grid[guard.Position].Value = VisitedMarker;
        var dirWalked = visited.AddOrUpdate(
            guard.Position,
            new Dictionary<GuardMoveVector, int> { { guard, 1 }, },
            (p, i) =>
            {
                if (!i.TryGetValue(guard, out var val))
                {
                    val = i[guard] = 0;
                }
                i[guard]++;
                return i;
            });
        var nextFace = GetNextFacing(guard.Direction);
        var rightPath = guard.Position + GuardMap[nextFace];
        var forward = guard.Position + GuardMap[guard.Direction];
        var forward2 = forward + GuardMap[guard.Direction];
        var fowardInBounds = grid.InBounds(forward);
        var foward2InBounds = grid.InBounds(forward2);
    }

    public IEnumerable<object> Part1()
    {
        var grid = new Grid<char>(this.Grid.Select(a => a with { }).ToList());

        var startedPart2 = false;
        ConcurrentDictionary<Position<int>, VisitedValueType> visited = new();
        HashSet<GuardMoveVector> blockSpots = new();
        foreach (var step in WalkGrid(grid, visited, blockSpots))
        {
            if (!(step is string))
            {
                if (!startedPart2)
                {
                    StepsTaken1 = visited.Count;

                    startedPart2 = true;
                }
                else
                {
                    //part 2
                    var doubleCrossed = visited.Where(kvp => kvp.Value.Count > 1).ToList();

                    StepsTaken2 = blockSpots.Count;
                }
            }
            yield return step;
        }
    }

    /// <summary>
    /// Part 2: every cell where one new obstacle traps the guard in a loop.
    /// Detail for the UI (one map per obstacle) is only built if <see cref="Step2Result.Steps"/> is read.
    /// </summary>
    public Step2Result Part2(Step1Context soFar)
    {
        var blocks = FindLoopBlocks(Grid, soFar.InitialGuard);
        return new Step2Result
        {
            PossiblePositionsToBlock = blocks,
            Steps = new(() => DescribeBlocks(Grid, blocks)),
        };
    }

    public IEnumerable<object> WalkGrid(
        Grid<char> grid,
        ConcurrentDictionary<Position<int>, VisitedValueType> visited,
        HashSet<GuardMoveVector> blockSpots,
        Func<GuardMoveVector, ConcurrentDictionary<Position<int>, VisitedValueType>, HashSet<GuardMoveVector>, Grid<char>, int, bool>? part2 = default,
        GuardMoveVector? initialGuard = default,
        int permutation = default)
    {
        GuardMoveVector guard;

        initialGuard = guard = initialGuard ?? grid
            .Where(a => FacingPreValue.IndexOf(a.Value) != -1)
            .Select(a => new GuardMoveVector((GuardFacing)FacingPreValue.IndexOf(a.Value), a.Position))
            .ToList()
            .Single();

        // walk until wall, print, turn, continue
        while (grid.InBounds(guard.Position + GuardMap[guard.Direction])
            && (part2 is null || !part2.Invoke(guard, visited, blockSpots, grid, permutation)))
        {
            var next = grid[guard.Position + GuardMap[guard.Direction]];
            var walkableSpaces = part2 is null ? ValidSpaces : ValidLoopSpaces;
            if (!walkableSpaces.Contains(next.Value))
            {
                //turn
                guard = guard with { Direction = GetNextFacing(guard.Direction) };

                if (!walkableSpaces.Contains(grid[guard.Position].Value))
                    grid[guard.Position].Value = FacingPreValue[(int)guard.Direction];
                if (this.Debug())
                    yield return grid.ToString();
                continue;
            }
            if (this.Debug())
                yield return grid.ToString();
            MarkVisited(grid, guard, visited, blockSpots, part2 is not null, permutation);
            // walk forward
            guard = guard with { Position = next.Position };
        }
        MarkVisited(grid, guard, visited, blockSpots, part2 is not null, permutation, true, part2 is not null && part2.Invoke(guard, visited, blockSpots, grid, permutation));
        if (part2 is null)
        {
            yield return new Step1Context
            {
                Id = "part1",
                Grid = grid,
                Successful = true,
                VisitedCount = visited.Count,
                InitialGuard = initialGuard,
            };
        }
        else
        {
            // part 2
            // basically if I see a path in the direction I've been, i'm infinite
            var retval = part2.Invoke(guard, visited, blockSpots, grid, permutation);
            yield return retval;
        }
    }

    public static bool IsInfinite(
        GuardMoveVector guard,
        ConcurrentDictionary<Position<int>, VisitedValueType> visited,
        HashSet<GuardMoveVector> blockSpots,
        Grid<char> grid,
        int permutation)
    {
        var visitedInSameDirection = visited.TryGetValue(guard.Position, out var dirsWalked)
            && dirsWalked.TryGetValue(guard, out var numTimesWalked)
            && numTimesWalked > 1;
        var guardStepInBounds = grid.InBounds(guard.Position + GuardMap[guard.Direction]);
        var retval = visitedInSameDirection && guardStepInBounds;
        return retval;
    }

    internal static GuardFacing GetNextFacing(GuardFacing dir)
    {
        return (GuardFacing)((((int)dir) + 1) % FacingPreValue.Length);
    }

    public record Step1Context()
    {
        public required string Id { get; init; }
        public required Grid<char> Grid { get; init; }
        public required bool Successful { get; init; }
        public required int VisitedCount { get; init; }
        public required GuardMoveVector InitialGuard { get; init; }
        public object? Preview { get; init; }
    }

    public record Step2Context()
    {
        public required string Id { get; init; }
        public bool Successful { get; internal set; }
        public Grid<char>? Grid { get; init; }
        public object? Preview => Steps.FirstOrDefault();
        public required IReadOnlyCollection<object> Steps { get; init; }
    }
    public record Step2Result()
    {
        /// <summary>
        /// Cells where one new obstacle traps the guard in a loop; the part 2 answer is its count.
        /// </summary>
        public required HashSet<Position<int>> PossiblePositionsToBlock { get; init; }

        /// <summary>
        /// One debug entry per obstacle; built only when read.
        /// </summary>
        public required Lazy<IReadOnlyCollection<Step2Context>> Steps { get; init; }
    }

    /// <summary>
    /// Every cell where one new obstacle makes the guard walk in a loop.
    /// Walks the part 1 route once. The first time the guard is about to step onto a cell, it tries an obstacle
    /// there and checks for a loop from where the guard stands: the route up to that point is unchanged, so there
    /// is no need to replay it from the start. The start cell is never blocked.
    /// </summary>
    public static HashSet<Position<int>> FindLoopBlocks(Grid<char> grid, GuardMoveVector guard)
    {
        var room = new Room(ToWalls(grid), grid.Rows, grid.Cols);
        var turnsSeen = new int[room.Walls.Length * 4];
        var tried = new HashSet<int> { room.Index(guard.Position.X, guard.Position.Y) };
        var blocks = new HashSet<Position<int>>();
        var (x, y, dir) = (guard.Position.X, guard.Position.Y, (int)guard.Direction);
        var run = 0;

        while (room.InBounds(x + Dx[dir], y + Dy[dir]))
        {
            var next = room.Index(x + Dx[dir], y + Dy[dir]);
            if (room.Walls[next])
            {
                dir = TurnClockwise(dir);
                continue;
            }

            // First visit to this cell: try blocking it. Each attempt gets a new run number, so turnsSeen never needs clearing.
            if (tried.Add(next) && Loops(room, x, y, dir, next, turnsSeen, ++run))
            {
                blocks.Add(new Position<int>(x + Dx[dir], y + Dy[dir]));
            }

            (x, y) = (x + Dx[dir], y + Dy[dir]);
        }

        return blocks;
    }

    /// <summary>
    /// Walk from (<paramref name="x"/>, <paramref name="y"/>) facing <paramref name="dir"/> with an extra obstacle at
    /// <paramref name="block"/>. True when the guard turns at the same cell, facing the same way, twice (a loop);
    /// false when it walks off the map. Only turns are recorded, since any loop must repeat a turn.
    /// </summary>
    private static bool Loops(Room room, int x, int y, int dir, int block, int[] turnsSeen, int run)
    {
        while (room.InBounds(x + Dx[dir], y + Dy[dir]))
        {
            var next = room.Index(x + Dx[dir], y + Dy[dir]);
            if (room.Walls[next] || next == block)
            {
                var turn = (room.Index(x, y) * 4) + dir;
                if (turnsSeen[turn] == run)
                {
                    return true;
                }

                turnsSeen[turn] = run;
                dir = TurnClockwise(dir);
                continue;
            }

            (x, y) = (x + Dx[dir], y + Dy[dir]);
        }

        return false;
    }

    /// <summary>
    /// The map flattened to one bool per cell, true where there is an obstacle. Index with <see cref="Room.Index"/>.
    /// </summary>
    private static bool[] ToWalls(Grid<char> grid)
    {
        return Enumerable.Range(0, grid.Rows * grid.Cols)
            .Select(i => grid[new Position<int>(i % grid.Cols, i / grid.Cols)].Value == Obstacle)
            .ToArray();
    }

    /// <summary>
    /// One map per obstacle, with the obstacle drawn as <see cref="BlockMarker"/>, for the UI's debug view.
    /// </summary>
    private static IReadOnlyCollection<Step2Context> DescribeBlocks(Grid<char> grid, HashSet<Position<int>> blocks)
    {
        return blocks
            .Select(block => new Step2Context
            {
                Id = $"({block.X},{block.Y})",
                Steps = [WithBlock(grid, block).ToString()],
                Successful = true,
            })
            .ToList();
    }

    private static Grid<char> WithBlock(Grid<char> grid, Position<int> block)
    {
        return new(grid.Select(cell => cell.Position == block
            ? cell with { Value = BlockMarker }
            : cell));
    }

    /// <summary>
    /// Turn a facing index 90° clockwise: Up → Right → Down → Left → Up (the <see cref="GuardFacing"/> order).
    /// </summary>
    private static int TurnClockwise(int dir) => (dir + 1) % 4;

    /// <summary>
    /// Step per <see cref="GuardFacing"/> index (Up, Right, Down, Left); Y grows down.
    /// </summary>
    private static readonly int[] Dx = [0, 1, 0, -1];
    private static readonly int[] Dy = [-1, 0, 1, 0];

    /// <summary>
    /// The map as flat arrays for the part 2 hot loop.
    /// </summary>
    private readonly record struct Room(bool[] Walls, int Rows, int Cols)
    {
        public bool InBounds(int x, int y) => x >= 0 && y >= 0 && x < Cols && y < Rows;

        public int Index(int x, int y) => (y * Cols) + x;
    }
}