namespace AdventOfCode.Helpers;

public static class IComparableExtensions
{
    public static bool Between<T>(this T test, T min, T max)
        where T : IComparable<T>
    {
        return test.CompareTo(min) >= 0
            && test.CompareTo(max) <= 0;
    }

}