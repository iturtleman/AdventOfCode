namespace AdventOfCode2024.Helpers;

using System.Diagnostics;
using System.Numerics;


[DebuggerDisplay("[{Start}..{End}] Len:{Length}")]
public record struct Range<T>(T Start, T End) where T : INumber<T>
{
    public T Length => End - Start + T.One;

    public bool Contains(Range<T> target)
    {
        return Start <= target.Start && End >= target.End;
    }
    public bool Intersects(Range<T> target)
    {
        return target.Start <= End && target.End >= Start;
    }

    public Range<T>? Intersection(Range<T> target)
    {
        if (!Intersects(target))
        {
            return default;
        }
        return new Range<T>(T.Max(target.Start, Start), T.Min(target.End, End));
    }

    /// <summary>
    /// Returns this split where it intersects with <see cref="target"/>
    /// </summary>
    /// <param name="target">target range on which to split self</param>
    /// <returns>1..3 ranges if <see cref="target"/> overlaps this range or not</returns>
    public IEnumerable<Range<T>> BreakOn(Range<T> target)
    {
        if (Equals(target) || !Intersects(target) || target.Contains(this))
        {
            yield return this;
            yield break;
        }
        else if (Contains(target))
        {
            /*I have all of it*/
            var intersect = Intersection(target)!.Value;
            if (!intersect.Start.Equals(Start))
            {
                yield return new Range<T>(Start, intersect.Start - T.One);
            }
            yield return intersect;
            if (!intersect.End.Equals(End))
            {
                yield return new Range<T>(intersect.End + T.One, End);
            }
            yield break;
        }

        /*  the part between my start and it's start*/
        if (Start < target.Start)
        {
            var intersect = Intersection(target);
            if (intersect is not null)
                yield return intersect!.Value;
            yield return new Range<T>(Start, target.Start - T.One);
        }

        /*  the part between target's end and my end*/
        if (End > target.End)
        {
            yield return new Range<T>(target.End + T.One, End);
            var intersect = Intersection(target);
            if (intersect is not null)
                yield return intersect!.Value;
        }
    }
}