namespace AdventOfCode.Helpers;

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

public class Grid<TPos, T> : IReadOnlyDictionary<Position<TPos>, GridData<TPos, T>>
    where TPos : unmanaged, INumber<TPos>, IConvertible
{
    protected readonly Dictionary<Position<TPos>, GridData<TPos, T>> grid;

    public Grid(IEnumerable<GridData<TPos, T>> grid)
    {
        this.grid = grid.ToDictionary(a => a.Position, a => a);
        Rows = this.grid.Max(a => a.Key.Y + TPos.One);
        Cols = this.grid.Max(a => a.Key.X + TPos.One);
    }

    public GridData<TPos, T> this[Position<TPos> key] => ((IReadOnlyDictionary<Position<TPos>, GridData<TPos, T>>)grid)[key];

    public TPos Rows { get; }
    public TPos Cols { get; }

    public IEnumerable<Position<TPos>> Keys => ((IReadOnlyDictionary<Position<TPos>, GridData<TPos, T>>)grid).Keys;

    public IEnumerable<GridData<TPos, T>> Values => ((IReadOnlyDictionary<Position<TPos>, GridData<TPos, T>>)grid).Values;

    public int Count => ((IReadOnlyCollection<KeyValuePair<Position<TPos>, GridData<TPos, T>>>)grid).Count;

    public bool ContainsKey(Position<TPos> key)
    {
        return ((IReadOnlyDictionary<Position<TPos>, GridData<TPos, T>>)grid).ContainsKey(key);
    }

    public IEnumerator<KeyValuePair<Position<TPos>, GridData<TPos, T>>> GetEnumerator()
    {
        return ((IEnumerable<KeyValuePair<Position<TPos>, GridData<TPos, T>>>)grid).GetEnumerator();
    }

    public bool TryGetValue(Position<TPos> key, [MaybeNullWhen(false)] out GridData<TPos, T> value)
    {
        return ((IReadOnlyDictionary<Position<TPos>, GridData<TPos, T>>)grid).TryGetValue(key, out value);
    }

    public IEnumerable<GridData<TPos, T>> Where(Func<GridData<TPos, T>, bool> predicate)
    {
        return grid.Select(a => a.Value).Where(val => predicate(val));
    }
    public IEnumerable<TRes> Select<TRes>(Func<GridData<TPos, T>, TRes> predicate)
    {
        return grid.Values.Select(predicate);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return ((IEnumerable)grid).GetEnumerator();
    }

    public bool InBounds(Position<TPos> data)
    {
        return data.X >= TPos.Zero
            && data.Y >= TPos.Zero
            && data.X < Cols
            && data.Y < Rows;
    }

    public override string ToString()
    {
        var lines = grid.Select(kvp => kvp.Value.Value)
            .Chunk(Cols.ToInt32(CultureInfo.InvariantCulture))
            .Select(a => string.Join(string.Empty, a))
            .ToList();
        return string.Join("\n", lines);
    }
}

public class Grid<T> : Grid<int, T>
{
    public Grid(IEnumerable<GridData<T>> grid)
        : base(grid)
    {
    }

    /// <summary>
    /// The cell at <paramref name="key"/>, typed as the <see cref="GridData{T}"/> it was built from.
    /// </summary>
    public new GridData<T> this[Position<int> key] => (GridData<T>)base[key];

    public IEnumerable<GridData<T>> Where(Func<GridData<T>, bool> predicate)
    {
        return grid
            .Select(a => a.Value)
            .Where(val => predicate((GridData<T>)val))
            .Select(a => (GridData<T>)a);
    }

    public IEnumerable<TRes> Select<TRes>(Func<GridData<T>, TRes> predicate)
    {
        return grid.Values
            .Select(a => (GridData<T>)a)
            .Select(predicate);
    }
}