using System.Numerics;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Functions;

public static class StandardCauchyFunctions
{
    #region Probability Functions

    public static T ProbabilityDensity<T>(T x) where T : IFloatingPointIeee754<T>
    {
        return T.Exp(LogProbabilityDensity(x));
    }

    public static T LogProbabilityDensity<T>(T x) where T : IFloatingPointIeee754<T>
    {
        if (T.IsNaN(x))
            return T.NaN;

        return -T.Log(T.Pi) - LogQuadraticTerm(T.Log(T.Abs(x)));
    }

    public static T CumulativeDistribution<T>(T x) where T : IFloatingPointIeee754<T>
    {
        return T.Exp(LogCumulativeDistribution(x));
    }

    public static T LogCumulativeDistribution<T>(T x) where T : IFloatingPointIeee754<T>
    {
        if (T.IsNaN(x))
            return T.NaN;

        var logTail = LogTail(T.Log(T.Abs(x)));

        return x <= T.Zero
            ? logTail
            : LogMath.LogOneMinusExp(logTail);
    }

    public static T Quantile<T>(T p) where T : IFloatingPointIeee754<T>
    {
        return Quantile(p, T.Zero, T.One);
    }

    public static T Quantile<T>(T p, T location, T scale)
        where T : IFloatingPointIeee754<T>
    {
        MathArgumentException.ThrowIfNotFinite(p);
        MathArgumentException.ThrowIfNotFinite(location);
        MathArgumentException.ThrowIfNotFinite(scale);
        
        MathArgumentException.ThrowIfNotInRange(p, Interval.Closed(T.Zero, T.One));
        MathArgumentException.ThrowIfNegativeOrZero(scale);

        if (p == T.Zero)
            return T.NegativeInfinity;

        if (p == T.One)
            return T.PositiveInfinity;

        var half = Numbers<T>.Half;

        if (p == half)
            return location;

        var lower = p < half;
        var tail = lower ? p : T.One - p;

        if (tail < half * half)
        {
            var tangent = T.TanPi(tail);
            var offset = scale / tangent;

            return lower
                ? location - offset
                : location + offset;
        }

        var z = T.TanPi(half - tail);

        if (lower)
            z = -z;

        return T.FusedMultiplyAdd(scale, z, location);
    }

    #endregion

    #region Reliability

    public static T SurvivalFunction<T>(T x) where T : IFloatingPointIeee754<T>
    {
        return T.Exp(LogSurvivalFunction(x));
    }

    public static T LogSurvivalFunction<T>(T x) where T : IFloatingPointIeee754<T>
    {
        return LogCumulativeDistribution(-x);
    }

    public static T HazardFunction<T>(T x) where T : IFloatingPointIeee754<T>
    {
        return T.Exp(LogHazardFunction(x));
    }

    public static T LogHazardFunction<T>(T x) where T : IFloatingPointIeee754<T>
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (T.IsInfinity(x))
            return T.NegativeInfinity;

        return LogProbabilityDensity(x) - LogSurvivalFunction(x);
    }

    public static T CumulativeHazardFunction<T>(T x) where T : IFloatingPointIeee754<T>
    {
        return -LogSurvivalFunction(x);
    }

    #endregion

    #region Numerical Functions

    public static T LogQuadraticTerm<T>(T logAbsoluteX) where T : IFloatingPointIeee754<T>
    {
        return LogMath.Softplus(Numbers<T>.Two * logAbsoluteX);
    }

    public static T LogTail<T>(T logAbsoluteX) where T : IFloatingPointIeee754<T>
    {
        if (T.IsNaN(logAbsoluteX))
            return T.NaN;

        var half = Numbers<T>.Half;

        if (logAbsoluteX <= T.Zero)
        {
            var x = T.Exp(logAbsoluteX);
            return T.Log(half - T.AtanPi(x));
        }

        var inverse = T.Exp(-logAbsoluteX);

        if (inverse == T.Zero || !T.IsNormal(inverse))
            return -logAbsoluteX - T.Log(T.Pi);

        var tail = T.AtanPi(inverse);

        if (tail == T.Zero || !T.IsNormal(tail))
            return -logAbsoluteX - T.Log(T.Pi);

        return T.Log(tail);
    }

    #endregion
}