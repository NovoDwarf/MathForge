using System.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerics.Integers;

public static class IntegerRatio
{
    public static T Calculate<T>(BigInteger numerator, BigInteger denominator) where T : IFloatingPointIeee754<T> 
        => T.CreateSaturating(Calculate(numerator, denominator));

    public static double Calculate(BigInteger numerator, BigInteger denominator)
    {
        if (denominator.IsZero)
            throw new DivideByZeroException();

        if (numerator.IsZero)
            return 0.0;

        var n = ScaledInteger.Create(numerator);
        var d = ScaledInteger.Create(denominator);

        var mantissa = n.Mantissa / d.Mantissa;
        var exponent = n.Exponent - d.Exponent;

        return exponent switch
        {
            > 1200 => Math.CopySign(double.PositiveInfinity, mantissa),
            < -1200 => Math.CopySign(0.0, mantissa),    
            _ => Math.ScaleB(mantissa, (int)exponent)
        };
    }

    public static T Log<T>(BigInteger numerator, BigInteger denominator) where T : IFloatingPointIeee754<T> 
        => T.CreateSaturating(Log(numerator, denominator));

    public static double Log(BigInteger numerator, BigInteger denominator)
    {
        MathArgumentException.ThrowIfNegative(numerator.Sign);
        MathArgumentException.ThrowIfNegativeOrZero(denominator.Sign);
      
        if (numerator.IsZero)
            return double.NegativeInfinity;

        if (numerator == denominator)
            return 0.0;

        var difference = numerator - denominator;

        if (BigInteger.Abs(difference) * 2 <= denominator)
            return double.LogP1(Calculate(difference, denominator));

        var n = ScaledInteger.Create(numerator);
        var d = ScaledInteger.Create(denominator);

        return Math.Log(n.Mantissa / d.Mantissa) + (n.Exponent - d.Exponent) * Logs<double>.NaturalTwo;
    }
}