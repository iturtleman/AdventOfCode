namespace AdventOfCode.Helpers;

using System.Numerics;


public static class MathExtensions
{
    public static T GCF<T>(T a, T b) where T : INumber<T>
    {
        while (b != default(T))
        {
            var temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }

    public static T LCM<T>(T a, T b) where T : INumber<T>
    {
        return (a / GCF(a, b)) * b;
    }
}