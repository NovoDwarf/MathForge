using System.Numerics;
using MathForge.Intervals;
using MathForge.Numerical;
using MathForge.Numerical.Functions.Specials.Gamma;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Functions;

public static class StandardExponentialFunctions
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

        return x < T.Zero
            ? T.NegativeInfinity
            : -x;
    }

    public static T CumulativeDistribution<T>(T x) where T : IFloatingPointIeee754<T>
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (x <= T.Zero)
            return T.Zero;

        return -T.ExpM1(-x);
    }

    public static T LogCumulativeDistribution<T>(T x) where T : IFloatingPointIeee754<T>
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (x <= T.Zero)
            return T.NegativeInfinity;

        return LogMath.LogOneMinusExp(-x);
    }

    public static T Quantile<T>(T p)
        where T : IFloatingPointIeee754<T>
    {
        MathArgumentException.ThrowIfNotFinite(p);
        MathArgumentException.ThrowIfNotInRange(p, Interval.Closed(T.Zero, T.One));

        if (p == T.Zero)
            return T.Zero;

        if (p == T.One)
            return T.PositiveInfinity;

        return -T.LogP1(-p);
    }

    #endregion

    #region Reliability

    public static T SurvivalFunction<T>(T x) where T : IFloatingPointIeee754<T>
    {
        return T.Exp(LogSurvivalFunction(x));
    }

    public static T LogSurvivalFunction<T>(T x) where T : IFloatingPointIeee754<T>
    {
        if (T.IsNaN(x))
            return T.NaN;

        return x <= T.Zero
            ? T.Zero
            : -x;
    }

    public static T HazardFunction<T>(T x) where T : IFloatingPointIeee754<T>
    {
        if (T.IsNaN(x))
            return T.NaN;

        return x < T.Zero
            ? T.Zero
            : T.One;
    }

    public static T LogHazardFunction<T>(T x) where T : IFloatingPointIeee754<T>
    {
        if (T.IsNaN(x))
            return T.NaN;

        return x < T.Zero
            ? T.NegativeInfinity
            : T.Zero;
    }

    public static T CumulativeHazardFunction<T>(T x) where T : IFloatingPointIeee754<T>
    {
        return -LogSurvivalFunction(x);
    }

    #endregion

    #region Moments

    public static double RawMoment(int order)
    {
        return Math.Exp(LogRawMoment(order));
    }

    public static double LogRawMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        return LogGammaFunction.Calculate(order + 1.0);
    }

    public static double CentralMoment(int order)
    {
        return Math.Exp(LogCentralMoment(order));
    }

    public static double LogCentralMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        return LogDerangementNumber.Calculate(order);
    }

    public static double StandardizedMoment(int order)
    {
        return CentralMoment(order);
    }

    public static double Cumulant(int order)
    {
        return Math.Exp(LogCumulant(order));
    }

    public static double LogCumulant(int order)
    {
        MathArgumentException.ThrowIfNegativeOrZero(order);

        return LogGammaFunction.Calculate((double)order);
    }

    #endregion

    #region Generating Functions

    public static T MomentGeneratingFunction<T>(T t) where T : IFloatingPointIeee754<T>
    {
        return T.Exp(LogMomentGeneratingFunction(t));
    }

    public static T LogMomentGeneratingFunction<T>(T t) where T : IFloatingPointIeee754<T>
    {
        if (T.IsNaN(t))
            return T.NaN;

        if (t >= T.One)
            return T.PositiveInfinity;

        return -T.LogP1(-t);
    }

    #endregion
}