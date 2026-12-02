namespace AdventOfCode2025.Helpers;

using System.Collections;
using System.Diagnostics;
using System.Numerics;
using System.Text.RegularExpressions;

[DebuggerDisplay("[{Start}..{End}] Len:{Length}")]
public record struct Range<T>(T Start, T End) : IEnumerable<T>
    where T : INumber<T>
{
    public T Length => End - Start + T.One;

    public bool Contains(Range<T> target)
    {
        return Start <= target.Start && End >= target.End;
    }

    public bool Contains(T target)
    {
        return Start <= target && End >= target;
    }

    public bool Intersects(Range<T> target)
    {
        return target.Start <= End && target.End >= Start;
    }

    public bool AreConsecutive(Range<T> target)
    {
        return target.Start <= End + T.One && target.End >= Start;
    }

    public Range<T>? Intersection(Range<T> target)
    {
        if (!Intersects(target))
        {
            return default;
        }
        return new Range<T>(T.Max(target.Start, Start), T.Min(target.End, End));
    }

    public Range<T>? Union(Range<T> target)
    {
        if (!AreConsecutive(target))
        {
            return default;
        }
        return new Range<T>(T.Min(target.Start, Start), T.Max(target.End, End));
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
    public IEnumerator<T> GetEnumerator()
    {
        for (var v = Start; v <= End; v++)
        {
            yield return v;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public static implicit operator Range<T>(string input)
    {
        return Parse(input);
    }

    /// <summary>
    ///     Parse a <see cref="Range{T}"/> from the provided <see cref="string"/>.
    /// </summary>
    /// <param name="s">The <see cref="string"/> to parse</param>
    /// <returns>The <see cref="Range{T}"/> represented by the provided <see cref="string"/></returns>
    public static Range<T> Parse(string s)
    {
        //  Ranges are often written as "<min>-<max>", we can use a regex to attempt to match this pattern first
        //  in order to avoid issues with parsing the range delimiter '-' as a negative sign.
        //
        var match = Regex.Match(input: s, pattern: @"(?<Min>-?\d+)\s*-\s*(?<Max>-?\d+)", RegexOptions.Compiled, TimeSpan.FromSeconds(1));
        if (match.Success)
        {
            return new Range<T>
            {
                Start = match.Groups["Min"].Value.ParseNumber<T>(),
                End = match.Groups["Max"].Value.ParseNumber<T>(),
            };
        }

        var numbers = s.ParseNumbers<T>();
        return new Range<T>
        {
            Start = numbers[0],
            End = numbers[1],
        };
    }
}