namespace AdventOfCode2026.Puzzle9;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>
/// Part 2: give every damaged trace a shape so that all the traces on the board form one single circuit.
/// <para>
/// Each tile that isn't an obstruction holds a set of candidate shapes, as a bitmask over <see cref="Shapes"/>.
/// <see cref="Propagate"/> does what <see cref="Puzzle09er.Repair"/> does (drop any shape a neighbour can't agree
/// with), but only revisits tiles next to one that changed. When that settles, <see cref="Search"/> picks the
/// undecided tile with the fewest candidates and tries each, rejecting a board that contradicts itself or closes a
/// loop that leaves other traces out (<see cref="HasClosedSubCircuit"/>).
/// </para>
/// </summary>
public static class Puzzle09Circuit
{
    private static readonly char[] Shapes = [.. Puzzle09er.Connections.Keys];

    private static readonly int AllShapes = (1 << Shapes.Length) - 1;

    /// <summary>
    /// For each direction, indexed by <c>(int)direction</c>, the bitmask of shapes that connect that way.
    /// </summary>
    private static readonly int[] ConnectingShapes = GridDirectionsExtensions.All
        .Select(direction => Enumerable
            .Range(0, Shapes.Length)
            .Where(shape => Puzzle09er.Connections[Shapes[shape]].Contains(direction))
            .Sum(shape => 1 << shape))
        .ToArray();

    /// <summary>
    /// The board with every damaged trace filled in so all traces form one circuit, or null if none does.
    /// </summary>
    public static Grid<char>? Solve(Grid<char> board)
    {
        var layout = CircuitBoard.Of(board);
        var start = board.Values
            .OrderBy(tile => layout.Index(tile.Position))
            .Select(tile => tile.Value == Puzzle09er.Obstruction
                ? 0
                : tile.Value == Puzzle09er.Damaged
                    ? AllShapes
                    : 1 << Array.IndexOf(Shapes, tile.Value))
            .ToArray();

        var solved = Search(layout, start, Enumerable.Range(0, start.Length));

        return solved is null
            ? null
            : new Grid<char>(board.Select(tile => new GridData<char>
            {
                Position = tile.Position,
                Value = tile.Value == Puzzle09er.Obstruction
                    ? tile.Value
                    : Shapes[BitOperations.TrailingZeroCount(solved[layout.Index(tile.Position)])],
            }));
    }

    /// <summary>
    /// Settle <paramref name="candidates"/> after the tiles in <paramref name="changed"/> changed, then guess the
    /// least certain tile until every tile is decided. Null when no single circuit is possible from here.
    /// </summary>
    private static int[]? Search(CircuitBoard layout, int[] candidates, IEnumerable<int> changed)
    {
        var settled = Propagate(layout, candidates, changed);
        if (settled is null || HasClosedSubCircuit(layout, settled))
        {
            return null;
        }

        var undecided = Enumerable
            .Range(0, settled.Length)
            .Where(tile => BitOperations.PopCount((uint)settled[tile]) > 1)
            .ToList();

        if (undecided.Count == 0)
        {
            // every tile decided and no loop is short, so they are all one circuit
            return settled;
        }

        var guess = undecided.MinBy(tile => BitOperations.PopCount((uint)settled[tile]));
        return Enumerable
            .Range(0, Shapes.Length)
            .Where(shape => (settled[guess] & (1 << shape)) != 0)
            .Select(shape => Search(layout, With(settled, guess, 1 << shape), layout.Neighbours[guess].Where(n => n >= 0).Append(guess)))
            .FirstOrDefault(solution => solution is not null);
    }

    private static int[] With(int[] candidates, int tile, int mask)
    {
        var copy = (int[])candidates.Clone();
        copy[tile] = mask;
        return copy;
    }

    /// <summary>
    /// A copy of <paramref name="candidates"/> with every shape a neighbour can't agree with removed, starting from
    /// <paramref name="changed"/> and revisiting the neighbours of anything that narrows. Null if a tile runs out.
    /// </summary>
    private static int[]? Propagate(CircuitBoard layout, int[] candidates, IEnumerable<int> changed)
    {
        var result = (int[])candidates.Clone();
        var queued = new bool[result.Length];
        var queue = new Queue<int>();
        foreach (var tile in changed.Where(tile => layout.Blocked[tile] == false))
        {
            queued[tile] = true;
            queue.Enqueue(tile);
        }

        while (queue.TryDequeue(out var tile))
        {
            queued[tile] = false;
            var possibleAgreedShapes = GetPosibleShapes(layout, result, tile);
            if (possibleAgreedShapes == 0)
            {
                return null;
            }

            if (possibleAgreedShapes != result[tile])
            {
                result[tile] = possibleAgreedShapes;
                foreach (var neighbour in layout.Neighbours[tile].Where(n => n >= 0 && queued[n] == false))
                {
                    queued[neighbour] = true;
                    queue.Enqueue(neighbour);
                }
            }
        }

        return result;
    }

    /// <summary>
    /// The shapes at <paramref name="tile"/> that every neighbour can agree with: it connects a way exactly when the
    /// neighbour that way can connect back. Off the board or into an obstruction, it can't connect.
    /// </summary>
    private static int GetPosibleShapes(CircuitBoard layout, int[] candidates, int tile)
    {
        return GridDirectionsExtensions.All.Aggregate(candidates[tile], (mask, direction) =>
        {
            var neighbour = layout.Neighbours[tile][(int)direction];
            var shapesTowardNeighbor = ConnectingShapes[(int)direction];
            if (neighbour < 0)
            {
                // off the board or into an obstruction: there are no candidates to read, and nothing can connect
                return mask & ~shapesTowardNeighbor;
            }

            var shapesFromNeighborBack = ConnectingShapes[(int)direction.Opposite()];
            var canConnectBack = ((candidates[neighbour] & shapesFromNeighborBack) != 0 // neighbour can connect back / unknown that is possibly valid
                ? shapesTowardNeighbor
                : 0);
            var neighborCannotNotConnect = ((candidates[neighbour] & ~shapesFromNeighborBack) != 0 // neighbour cannot connect back (is already known to be something that cannot)
                ? ~shapesTowardNeighbor // negate
                : 0);
            return mask & (canConnectBack | neighborCannotNotConnect); // canConnect && !ConnectionDisallowed
        });
    }

    /// <summary>
    /// Whether some loop of decided traces is already closed while other traces are left out of it.
    /// </summary>
    private static bool HasClosedSubCircuit(CircuitBoard layout, int[] candidates)
    {
        var seen = new bool[candidates.Length];
        foreach (var start in Enumerable.Range(0, candidates.Length).Where(tile => IsDecided(candidates[tile])))
        {
            if (seen[start])
            {
                continue;
            }

            // walk the decided traces joined to this one; the walk is a closed loop if it never reaches an undecided one
            var size = 0;
            var open = false;
            var stack = new Stack<int>([start]);
            seen[start] = true;
            while (stack.TryPop(out var tile))
            {
                size++;
                foreach (var direction in GridDirectionsExtensions.All.Where(direction => (candidates[tile] & ConnectingShapes[(int)direction]) != 0))
                {
                    var neighbour = layout.Neighbours[tile][(int)direction];
                    if (IsDecided(candidates[neighbour]))
                    {
                        if (seen[neighbour] == false)
                        {
                            seen[neighbour] = true;
                            stack.Push(neighbour);
                        }
                    }
                    else
                    {
                        open = true;
                    }
                }
            }

            if (open == false && size < layout.TraceCount)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Constraints indicate only one possible value (e.g. bit) set.
    /// </summary>
    private static bool IsDecided(int mask) => BitOperations.PopCount((uint)mask) == 1;

    /// <summary>
    /// The board flattened to indexes <c>y · Width + x</c>.
    /// </summary>
    private record CircuitBoard
    {
        public required int Width { get; init; }

        /// <summary>
        /// Obstructions: no candidates, and nothing connects to them.
        /// </summary>
        public required bool[] Blocked { get; init; }

        /// <summary>
        /// Each tile's neighbour in each of <see cref="GridDirections"/>, indexed by <c>(int)direction</c>:
        /// −1 off the board or at an obstruction.
        /// </summary>
        public required int[][] Neighbours { get; init; }

        /// <summary>
        /// How many tiles must be traces: every one that isn't an obstruction.
        /// </summary>
        public required int TraceCount { get; init; }

        public int Index(Position<int> position) => position.Y * Width + position.X;

        public static CircuitBoard Of(Grid<char> board)
        {
            var width = board.Cols;
            var blocked = board.Values
                .OrderBy(tile => tile.Position.Y * width + tile.Position.X)
                .Select(tile => tile.Value == Puzzle09er.Obstruction)
                .ToArray();

            return new CircuitBoard
            {
                Width = width,
                Blocked = blocked,
                Neighbours = board.Values
                    .OrderBy(tile => tile.Position.Y * width + tile.Position.X)
                    .Select(tile => GridDirectionsExtensions.All
                        .Select(direction => tile.Position + direction.ToPosition())
                        .Select(next => board.InBounds(next) && blocked[next.Y * width + next.X] == false
                            ? next.Y * width + next.X
                            : -1)
                        .ToArray())
                    .ToArray(),
                TraceCount = blocked.Count(isBlocked => isBlocked == false),
            };
        }
    }
}
