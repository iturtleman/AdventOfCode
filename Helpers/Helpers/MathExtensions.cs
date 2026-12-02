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

    /// <summary>
    /// C#'s % can be negative (-18 % 100 == -18), so add m and wrap again to land in 0..m-1.
    /// </summary>
    public static T Mod<T>(T value, T modulus) where T : INumber<T>
        => ((value % modulus) + modulus) % modulus;

}