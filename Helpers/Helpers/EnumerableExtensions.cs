namespace AdventOfCode.Helpers;

public static class EnumerableExtensions
{
    public static IEnumerable<long> Range(long start, long count)
    {
        for (var i = 0; i < count; i++)
        {
            yield return start + i;
        }
    }

    public static IEnumerable<T> Cycle<T>(this IEnumerable<T> items)
    {
        while (true)
        {
            foreach (var item in items)
                yield return item;
        }
    }

    /// <summary>
    /// Take until condition is true
    /// </summary>
    /// <typeparam name="TSource">ze iterable type</typeparam>
    /// <param name="source">ze incoming iterable</param>
    /// <param name="predicate">ze condition</param>
    /// <returns>all items until <see cref="predicate"/> is true on an item </returns>
    public static IEnumerable<TSource> TakeUntilTrue<TSource>(
        this IEnumerable<TSource> source,
        Func<TSource, bool> predicate)
    {
        var done = false;
        return source
            .TakeWhile(item =>
             {
                 /* trick to exit 1 after done to include last node */
                 if (done)
                     return false;
                 if (predicate(item))
                 {
                     done = true;
                 }
                 return true;
             });
    }

    /// <summary>
    /// Aggregate while true
    /// </summary>
    /// <typeparam name="TSource">ze iterable input</typeparam>
    /// <typeparam name="TOut">ze single output </typeparam>
    /// <param name="source">ze incoming iterable</param>
    /// <param name="initial">ze start value</param>
    /// <param name="predicate">ze condition</param>
    /// <param name="aggFunc"><see cref="System.Linq.aggg"/></param>
    /// <returns></returns>
    public static TOut AggregateWhile<TSource, TOut>(
        this IEnumerable<TSource> source,
        TOut initial,
        Func<TOut, TSource, TOut> func,
        Func<TOut, bool> predicate)
    {
        using var e = source.GetEnumerator();
        var result = initial;
        while (e.MoveNext() && predicate(result = func(result, e.Current))) ;
        return result;
    }

    /// <summary>
    /// Aggregate until true
    /// </summary>
    /// <typeparam name="TSource">ze iterable type</typeparam>
    /// <param name="source">ze incoming iterable</param>
    /// <param name="initial">ze start value</param>
    /// <param name="predicate">ze condition</param>
    /// <param name="aggFunc"><see cref="System.Linq.aggg"/></param>
    /// <returns></returns>
    public static TOut AggregateUntil<TSource, TOut>(
        this IEnumerable<TSource> source,
        TOut initial,
        Func<TOut, TSource, TOut> func,
        Func<TOut, bool> predicate)
    {
        using var e = source.GetEnumerator();
        var result = initial;
        while (e.MoveNext() && !predicate(result = func(result, e.Current))) ;
        return result;
    }
}
