namespace AdventOfCode.Helpers;

using System.Numerics;

/// <summary>
/// An exact fraction, always stored in lowest terms with a positive denominator, so equal values compare equal.
/// Build one with <see cref="Of"/> or from a whole number (implicit from <see cref="long"/>).
/// </summary>
public readonly record struct Rational
{
    public required BigInteger Numerator { get; init; }

    /// <summary>
    /// Always positive. A <c>default(Rational)</c> has 0 here and is not a valid value; use <see cref="Zero"/>.
    /// </summary>
    public required BigInteger Denominator { get; init; }

    public static Rational Zero => Of(0, 1);

    public static Rational One => Of(1, 1);

    public bool IsZero => Numerator.IsZero;

    public bool IsInteger => Denominator.IsOne;

    /// <summary>
    /// <paramref name="numerator"/> / <paramref name="denominator"/>, reduced to lowest terms.
    /// </summary>
    public static Rational Of(BigInteger numerator, BigInteger denominator)
    {
        var divisor = BigInteger.GreatestCommonDivisor(numerator, denominator) * denominator.Sign;
        return denominator.IsZero
            ? throw new DivideByZeroException()
            : new Rational { Numerator = numerator / divisor, Denominator = denominator / divisor };
    }

    public static implicit operator Rational(long value) => Of(value, 1);

    public static Rational operator -(Rational value) => Of(-value.Numerator, value.Denominator);

    public static Rational operator +(Rational left, Rational right) =>
        Of(left.Numerator * right.Denominator + right.Numerator * left.Denominator, left.Denominator * right.Denominator);

    public static Rational operator -(Rational left, Rational right) => left + -right;

    public static Rational operator *(Rational left, Rational right) =>
        Of(left.Numerator * right.Numerator, left.Denominator * right.Denominator);

    public static Rational operator /(Rational left, Rational right) =>
        Of(left.Numerator * right.Denominator, left.Denominator * right.Numerator);

    /// <summary>
    /// The nearest <see cref="double"/>, e.g. for ordering or display; not exact.
    /// </summary>
    public double ToDouble() => (double)Numerator / (double)Denominator;

    public override string ToString()
    {
        return IsInteger
            ? $"{Numerator}"
            : $"{Numerator}/{Denominator}";
    }
}
