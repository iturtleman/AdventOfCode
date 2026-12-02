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

    public Step2Result Part2(Step1Context soFar)
    {
        var grid = soFar.Grid;
        // part 2 prep
        var index = 0;
        var s = grid.ToString();
        var distributedMappings = Enumerable.Range(0, soFar.VisitedCount)
            .Select(i => index++)
            .ToList()
            .AsParallel()
            .Select(i =>
            {
                var index = 0;
                var subG = new Grid<char>(grid.Select(a => a with
                {
                    Value =
                    a.Value == VisitedMarker && index++ == i
                        ? BlockMarker
                        : ToClear.Contains(a.Value) ? '.' : a.Value/*reset to not blocked for infinity check*/,
                }).ToList());

                var subGString = subG.ToString();
                var t = WalkGrid(subG, new(), new(), IsInfinite, soFar.InitialGuard, i);

                var steps = t.ToList();

                var last = (bool)steps.Last();

                var retval = new Step2Context
                {
                    Id = i.ToString(),
                    Grid = subG,
                    Steps = steps,
                    Successful = last,
                };
                return retval;
            })
            .Where(a => a.Successful)
            .ToArray();
        var initial = new Step2Context
        {
            Id = s,
            Steps = [grid.ToString(), true],
            Successful = true,
        };

        return new Step2Result
        {
            Steps = new(() => distributedMappings),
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
        public required Lazy<IReadOnlyCollection<Step2Context>> Steps { get; init; }
        public HashSet<Position<int>> PossiblePositionsToBlock => Steps.Value
            .SelectMany(a => a.Grid!.Where(a => a.Value == BlockMarker))
            .Select(a => a.Position)
            .ToHashSet();
    }
}