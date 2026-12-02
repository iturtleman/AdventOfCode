namespace AdventOfCode2024;

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Grid<T> : IReadOnlyDictionary<Position<int>, GridData<T>>
{
    private readonly Dictionary<Position<int>, GridData<T>> grid;

    public Grid(IEnumerable<GridData<T>> grid)
    {
        this.grid = grid.ToDictionary(a => a.Position, a => a);
        Rows = this.grid.Max(a => a.Key.Y + 1);
        Cols = this.grid.Max(a => a.Key.X + 1);
    }

    public GridData<T> this[Position<int> key] => ((IReadOnlyDictionary<Position<int>, GridData<T>>)grid)[key];

    public int Rows { get; }
    public int Cols { get; }

    public IEnumerable<Position<int>> Keys => ((IReadOnlyDictionary<Position<int>, GridData<T>>)grid).Keys;

    public IEnumerable<GridData<T>> Values => ((IReadOnlyDictionary<Position<int>, GridData<T>>)grid).Values;

    public int Count => ((IReadOnlyCollection<KeyValuePair<Position<int>, GridData<T>>>)grid).Count;

    public bool ContainsKey(Position<int> key)
    {
        return ((IReadOnlyDictionary<Position<int>, GridData<T>>)grid).ContainsKey(key);
    }

    public IEnumerator<KeyValuePair<Position<int>, GridData<T>>> GetEnumerator()
    {
        return ((IEnumerable<KeyValuePair<Position<int>, GridData<T>>>)grid).GetEnumerator();
    }

    public bool TryGetValue(Position<int> key, [MaybeNullWhen(false)] out GridData<T> value)
    {
        return ((IReadOnlyDictionary<Position<int>, GridData<T>>)grid).TryGetValue(key, out value);
    }

    public IEnumerable<GridData<T>> Where(Func<GridData<T>, bool> predicate)
    {
        return grid.Select(a => a.Value).Where(val => predicate(val));
    }
    public IEnumerable<TRes> Select<TRes>(Func<GridData<T>, TRes> predicate)
    {
        return grid.Values.Select(predicate);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return ((IEnumerable)grid).GetEnumerator();
    }

    internal bool InBounds(Position<int> data)
    {
        return data.X >= 0
            && data.Y >= 0
            && data.X < Cols
            && data.Y < Rows;
    }

    public override string ToString()
    {
        var lines = grid.Select(kvp => kvp.Value.Value)
            .Chunk(Cols)
            .Select(a => string.Join(string.Empty, a))
            .ToList();
        return string.Join("\n", lines);
    }
}
