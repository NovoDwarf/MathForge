using System.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Numerics.Integers;

/// <summary>Evaluates ratios without converting large integers to floating point first.</summary>
public static class IntegerRatio
{
    /// <summary>Returns the quotient in the requested precision.</summary>
    [Pure]
    public static T Calculate<T>(BigInteger numerator, BigInteger denominator) where T : IFloatingPointIeee754<T>
    {
        MathGuard.ThrowIfZero(denominator, MathGuardExceptionKind.DivideByZero, null, null);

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
        MathGuard.ThrowIfNegative(numerator.Sign);
        MathGuard.ThrowIfNegativeOrZero(denominator.Sign);

        if (numerator.IsZero)
            return T.NegativeInfinity;

        if (numerator == denominator)
            return T.Zero;

        var difference = numerator - denominator;

        if (BigInteger.Abs(difference) * 2 <= denominator)
            return LogMath.LogOnePlus(Calculate<T>(difference, denominator));

        var n = ScaledInteger<T>.Create(numerator);
        var d = ScaledInteger<T>.Create(denominator);

        var exponent = n.Exponent - d.Exponent;
        var logScale = typeof(T) == typeof(Half)
            ? T.CreateChecked(exponent * Math.Log(2d))
            : T.CreateChecked(exponent) * Logs<T>.NaturalTwo;
        
        return T.Log(n.Mantissa / d.Mantissa) + logScale;
    }
}
