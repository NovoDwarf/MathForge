using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Functions.Argus;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous;

[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
public sealed partial class ArgusLimitDistribution<T>
    : ContinuousDistribution<T>,
      IUnivariateMoments<T>,
      IRawMoments<T>,
      ICentralMoments<T>,
      IStandardizedMoments<T>,
      IIntervalSupport<T>,
      IMode<T>,
      IHazardFunction<T>,
      IDifferentialEntropy<T>
    where T : IFloatingPointIeee754<T>
{
    private static readonly T Two = Numbers<T>.Two;
    private static readonly T Three = Numbers<T>.Three;
    private static readonly T Half = Numbers<T>.Half;

    private static readonly UnivariateMoments<T> NormalizedMoments = ArgusLimitFunctions.Moments.ConvertTo<T>();

    private static readonly T NormalizedDeviation = T.CreateChecked(ArgusLimitFunctions.StandardDeviation);
    private static readonly T NormalizedMode = T.One / T.Sqrt(Two);

    public ArgusLimitDistribution() : this(T.One) { }

    public ArgusLimitDistribution(T scale)
    {
        MathArgumentException.ThrowIfNotFinite(scale);
        MathArgumentException.ThrowIfNegativeOrZero(scale);

        Scale = scale;

        Support = Interval.Closed(T.Zero, scale);
        ModalSet = new SingletonModalSet<T>(Mode);
    }

    public T Scale { get; }

    #region Characteristics

    public T Minimum => T.Zero;

    public T Maximum => Scale;

    public T Mean => Scale * NormalizedMoments.Mean;

    public T Mode => Scale * NormalizedMode;

    public T Variance => Scale * (Scale * NormalizedMoments.Variance);

    public T StandardDeviation => Scale * NormalizedDeviation;

    public T Skewness => NormalizedMoments.Skewness;

    public T ExcessKurtosis => NormalizedMoments.ExcessKurtosis;

    public T Kurtosis => NormalizedMoments.Kurtosis;

    public T DifferentialEntropy => T.Log(Scale) + T.CreateChecked(5.0 / 3.0) - T.Log(Numbers<T>.Six);

    public Interval<T> Support { get; }

    public IModalSet<T> ModalSet { get; }

    public UnivariateMoments<T> Moments => new(Mean, Variance, Skewness, ExcessKurtosis);

    public bool Contains(T value) => Support.Contains(value);

    #endregion

    #region Probability Functions

    public override T Quantile(T p)
    {
        ValidateProbability(p);

        if (p == T.Zero)
            return Minimum;

        if (p == T.One)
            return Maximum;

        var q = T.Cbrt(T.One - p);
        var ratio = (T.One + q) / (T.One + q + q * q);

        return Scale * (T.Sqrt(p) * T.Sqrt(ratio));
    }

    public override T ProbabilityDensity(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (x <= Minimum || x >= Maximum)
            return T.Zero;

        var y = x / Scale;
        var u = ComplementarySquare(x);

        return Three * y * T.Sqrt(u) / Scale;
    }

    public override T LogProbabilityDensity(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (x <= Minimum || x >= Maximum)
            return T.NegativeInfinity;

        return T.Log(Three) + LogNormalizedValue(x) + Half * LogComplementarySquare(x) - T.Log(Scale);
    }

    public override T CumulativeDistribution(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (x <= Minimum)
            return T.Zero;

        if (x >= Maximum)
            return T.One;

        var y = x / Scale;
        var s = T.Sqrt(ComplementarySquare(x));

        var result = y * y * ((T.One + s + s * s) / (T.One + s));

        return T.Clamp(result, T.Zero, T.One);
    }

    public T LogCumulativeDistribution(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (x <= Minimum)
            return T.NegativeInfinity;

        if (x >= Maximum)
            return T.Zero;

        var s = T.Sqrt(ComplementarySquare(x));
        var result = Two * LogNormalizedValue(x) + T.LogP1(s + s * s) - T.LogP1(s);

        return T.Min(T.Zero, result);
    }

    #endregion

    #region Reliability

    public T SurvivalFunction(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (x <= Minimum)
            return T.One;

        if (x >= Maximum)
            return T.Zero;

        var u = ComplementarySquare(x);

        return u * T.Sqrt(u);
    }

    public T LogSurvivalFunction(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (x <= Minimum)
            return T.Zero;

        if (x >= Maximum)
            return T.NegativeInfinity;

        return (Three * Half) * LogComplementarySquare(x);
    }

    public T HazardFunction(T x)
    {
        return T.Exp(LogHazardFunction(x));
    }

    public T LogHazardFunction(T x)
    {
        if (T.IsNaN(x) || x > Maximum)
            return T.NaN;

        if (x == Maximum)
            return T.PositiveInfinity;

        if (x <= Minimum)
            return T.NegativeInfinity;

        return T.Log(Three) + LogNormalizedValue(x) - T.Log(Scale) - LogComplementarySquare(x);
    }

    public T CumulativeHazardFunction(T x)
    {
        return -LogSurvivalFunction(x);
    }

    #endregion

    #region Moments

    public T RawMoment(int order)
    {
        return T.CreateSaturating(ArgusLimitFunctions.RawMoment(double.CreateChecked(Scale), order));
    }

    public T CentralMoment(int order)
    {
        return T.CreateSaturating(ArgusLimitFunctions.CentralMoment(double.CreateChecked(Scale), order));
    }

    public T StandardizedMoment(int order)
    {
        return T.CreateSaturating(ArgusLimitFunctions.StandardizedMoment(order));
    }

    #endregion

    #region Transformations

    private T ComplementarySquare(T x)
    {
        var y = x / Scale;

        return ((Scale - x) / Scale) * (T.One + y);
    }

    private T LogComplementarySquare(T x)
    {
        var y = x / Scale;

        if (y <= Half)
            return T.LogP1(-y * y);

        return T.Log((Scale - x) / Scale) + T.LogP1(y);
    }

    private T LogNormalizedValue(T x)
    {
        var y = x / Scale;

        return y > T.Zero
            ? T.Log(y)
            : T.Log(x) - T.Log(Scale);
    }

    #endregion

    #region Equality

    public override string ToString()
    {
        return $"Argus Limit Distribution [Scale = {Scale}]";
    }

    public override bool Equals(object? obj)
    {
        return obj is ArgusLimitDistribution<T> other && Scale.Equals(other.Scale);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(typeof(ArgusLimitDistribution<T>), Scale);
    }

    #endregion
}