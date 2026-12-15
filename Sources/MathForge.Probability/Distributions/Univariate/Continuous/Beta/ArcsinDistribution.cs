using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Beta;

[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
[UsedImplicitly]
public sealed class ArcsinDistribution<T> : ContinuousDistribution<T>,
    IUnivariateMoments<T>,
    IRawMoments<T>,
    ICentralMoments<T>,
    IStandardizedMoments<T>,
    IIntervalSupport<T>,
    IMultipleModes<T>,
    IHazardFunction<T>,
    IDifferentialEntropy<T>
    where T : IFloatingPointIeee754<T>
{
    private static readonly T Half = Fractions<T>.Half;
    private static readonly T Two = Numbers<T>.Two;

    private static readonly IReadOnlyList<T> ModeValues = Array.AsReadOnly<T>([T.Zero, T.One]);
    private static readonly IModalSet<T> ModeSet = new FiniteModalSet<T>(ModeValues);
    private static readonly Interval<T> SupportInterval = Interval.Closed(T.Zero, T.One);

    #region Characteristics

    public T Mean => Half;

    public override T Median => Half;

    public T Variance => T.CreateChecked(0.125);

    public T StandardDeviation => T.Sqrt(Variance);

    public T Skewness => T.Zero;

    public T ExcessKurtosis => T.CreateChecked(-1.5);

    public T Kurtosis => T.CreateChecked(1.5);

    public T Minimum => T.Zero;

    public T Maximum => T.One;

    public Interval<T> Support => SupportInterval;

    public IReadOnlyList<T> Modes => ModeValues;

    public IModalSet<T> ModalSet => ModeSet;

    public T DifferentialEntropy => T.Log(T.Pi / Numbers<T>.Four);

    public UnivariateMoments<T> Moments => new(Mean, Variance, Skewness, ExcessKurtosis);

    public bool Contains(T value) => Support.Contains(value);

    #endregion

    #region Probability Functions

    public override T Quantile(T p)
    {
        ValidateProbability(p);

        if (p == T.Zero || p == T.One)
            return p;

        if (p == Half)
            return Half;

        if (p > Half)
        {
            var cos = T.SinPi((T.One - p) * Half);

            return T.One - cos * cos;
        }

        var sin = T.SinPi(p * Half);

        return sin * sin;
    }

    public override T ProbabilityDensity(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (x < T.Zero || x > T.One)
            return T.Zero;

        if (x == T.Zero || x == T.One)
            return T.PositiveInfinity;

        return T.One / (T.Pi * T.Sqrt(x) * T.Sqrt(T.One - x));
    }

    public override T LogProbabilityDensity(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (x < T.Zero || x > T.One)
            return T.NegativeInfinity;

        if (x == T.Zero || x == T.One)
            return T.PositiveInfinity;

        return -T.Log(T.Pi) - Half * (T.Log(x) + T.LogP1(-x));
    }

    public override T CumulativeDistribution(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (x <= T.Zero)
            return T.Zero;

        if (x >= T.One)
            return T.One;

        if (x > Half)
            return T.One - LowerTail(T.One - x);

        return LowerTail(x);
    }

    public override T LogCumulativeDistribution(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (x <= T.Zero)
            return T.NegativeInfinity;

        if (x >= T.One)
            return T.Zero;

        return x <= Half
            ? T.Log(LowerTail(x))
            : T.LogP1(-LowerTail(T.One - x));
    }

    #endregion

    #region Reliability

    public T SurvivalFunction(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (x <= T.Zero)
            return T.One;

        if (x >= T.One)
            return T.Zero;

        return x >= Half
            ? LowerTail(T.One - x)
            : T.One - LowerTail(x);
    }

    public T LogSurvivalFunction(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (x <= T.Zero)
            return T.Zero;

        if (x >= T.One)
            return T.NegativeInfinity;

        return x >= Half
            ? T.Log(LowerTail(T.One - x))
            : T.LogP1(-LowerTail(x));
    }

    public T HazardFunction(T x)
    {
        return T.Exp(LogHazardFunction(x));
    }

    public T LogHazardFunction(T x)
    {
        if (T.IsNaN(x) || x > T.One)
            return T.NaN;

        if (x < T.Zero)
            return T.NegativeInfinity;

        if (x == T.Zero || x == T.One)
            return T.PositiveInfinity;

        return LogProbabilityDensity(x) - LogSurvivalFunction(x);
    }

    public T CumulativeHazardFunction(T x)
    {
        return -LogSurvivalFunction(x);
    }

    #endregion

    #region Moments

    public T RawMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        var result = T.One;

        for (var i = 0; i < order; i++)
        {
            var k = T.CreateChecked(i + 1);

            result *= T.One - Half / k;
        }

        return result;
    }

    public T CentralMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        if ((order & 1) != 0)
            return T.Zero;

        return T.ScaleB(RawMoment(order / 2), -order);
    }

    public T StandardizedMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        if ((order & 1) != 0)
            return T.Zero;

        return T.ScaleB(RawMoment(order / 2), order / 2);
    }

    #endregion

    #region Equality

    public override string ToString()
    {
        return "Arcsin Distribution [Support = [0, 1]]";
    }

    public override bool Equals(object? obj)
    {
        return obj is ArcsinDistribution<T>;
    }

    public override int GetHashCode()
    {
        return typeof(ArcsinDistribution<T>).GetHashCode();
    }

    #endregion

    private static T LowerTail(T x)
    {
        return Two * T.AsinPi(T.Sqrt(x));
    }
}