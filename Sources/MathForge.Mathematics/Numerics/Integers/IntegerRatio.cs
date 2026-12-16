using System.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerics.Integers;

/// <summary>Evaluates ratios without converting large integers to floating point first.</summary>
public static class IntegerRatio
{
    /// <summary>Returns the quotient in the requested precision.</summary>
    [Pure]
    public static T Calculate<T>(BigInteger numerator, BigInteger denominator) where T : IFloatingPointIeee754<T>
    {
        if (denominator.IsZero)
            throw new DivideByZeroException();

        if (numerator.IsZero)
            return T.Zero;

        var n = ScaledInteger<T>.Create(numerator);
        var d = ScaledInteger<T>.Create(denominator);

        var mantissa = n.Mantissa / d.Mantissa;
        var exponent = n.Exponent - d.Exponent;

        return T.ScaleB(mantissa, int.CreateSaturating(exponent));
    }

    /// <summary>Returns the natural logarithm of a nonnegative ratio.</summary>
    [Pure]
    public static T Log<T>(BigInteger numerator, BigInteger denominator) where T : IFloatingPointIeee754<T>
    {
        MathArgumentException.ThrowIfNegative(numerator.Sign);
        MathArgumentException.ThrowIfNegativeOrZero(denominator.Sign);

        if (numerator.IsZero)
            return T.NegativeInfinity;

        if (numerator == denominator)
            return T.Zero;

        var difference = numerator - denominator;

        if (BigInteger.Abs(difference) * 2 <= denominator)
            return T.LogP1(Calculate<T>(difference, denominator));

        var n = ScaledInteger<T>.Create(numerator);
        var d = ScaledInteger<T>.Create(denominator);

        return T.Log(n.Mantissa / d.Mantissa) + T.CreateChecked(n.Exponent - d.Exponent) * Logs<T>.NaturalTwo;
    }
}
