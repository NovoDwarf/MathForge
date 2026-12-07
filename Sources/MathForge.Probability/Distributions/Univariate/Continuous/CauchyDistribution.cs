using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Core.Attributes;
using MathForge.Functions;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Continuous;

namespace MathForge.Distributions.Univariate.Continuous;

[Categories("Distributions", "Univariate", "Continuous", "Unbounded")]
public sealed partial class CauchyDistribution<T>
    : ContinuousDistribution<T>,
      IUnivariateMoments<T>,
      IMode<T>,
      IHazardFunction<T>,
      IDifferentialEntropy<T>
    where T : IFloatingPointIeee754<T>
{
    private static readonly T Half = Numbers<T>.Half;
    private static readonly T Two = Numbers<T>.Two;
    private static readonly T Four = Numbers<T>.Four;

    private static readonly T LogPi = T.Log(T.Pi);
    private static readonly T LogFourPi = T.Log(Four * T.Pi);

    private readonly T _logScale;

    public CauchyDistribution() : this(T.Zero, T.One) { }

    public CauchyDistribution(T location, T scale)
    {
        MathArgumentException.ThrowIfNotFinite(location);

        MathArgumentException.ThrowIfNotFinite(scale);
        MathArgumentException.ThrowIfNegativeOrZero(scale);

        Location = location;
        Scale = scale;

        _logScale = T.Log(scale);

        ModalSet = new SingletonModalSet<T>(location);
    }

    public T Location { get; }

    public T Scale { get; }

    public bool IsStandard =>
        Location == T.Zero && Scale == T.One;

    public bool IsSymmetric => true;

    #region Characteristics

    public T Minimum => T.NegativeInfinity;

    public T Maximum => T.PositiveInfinity;

    public T Mean => T.NaN;

    public override T Median => Location;

    public T Mode => Location;

    public T Variance => T.NaN;

    public T StandardDeviation => T.NaN;

    public T Skewness => T.NaN;

    public T ExcessKurtosis => T.NaN;

    public T Kurtosis => T.NaN;

    public T DifferentialEntropy => LogFourPi + _logScale;

    public T FirstQuartile => Location - Scale;

    public T ThirdQuartile => Location + Scale;

    public T InterquartileRange => Two * Scale;

    public T MedianAbsoluteDeviation => Scale;

    public UnivariateMoments<T> Moments => UnivariateMoments<T>.Undefined;

    public IModalSet<T> ModalSet { get; }

    public bool Contains(T value) => T.IsFinite(value);

    #endregion

    #region Sampling

    public override T Sample(IRandom random)
    {
        return CauchySampler.Sample(random, Location, Scale);
    }

    #endregion

    #region Probability Functions

    public override T Quantile(T p)
    {
        ValidateProbability(p);

        return StandardCauchyFunctions.Quantile(p, Location, Scale);
    }

    public override T ProbabilityDensity(T x)
    {
        return T.Exp(LogProbabilityDensity(x));
    }

    public override T LogProbabilityDensity(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (T.IsInfinity(x))
            return T.NegativeInfinity;

        var logAbsoluteZ = LogAbsoluteStandardized(x);

        return -LogPi - _logScale - StandardCauchyFunctions.LogQuadraticTerm(logAbsoluteZ);
    }

    public override T CumulativeDistribution(T x)
    {
        return T.Exp(LogCumulativeDistribution(x));
    }

    public T LogCumulativeDistribution(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (T.IsNegativeInfinity(x))
            return T.NegativeInfinity;

        if (T.IsPositiveInfinity(x))
            return T.Zero;

        if (x == Location)
            return -T.Log(Two);

        var logTail = CalculateLogTail(x);

        return x < Location
            ? logTail
            : LogMath.LogOneMinusExp(logTail);
    }

    #endregion

    #region Reliability

    public T SurvivalFunction(T x)
    {
        return T.Exp(LogSurvivalFunction(x));
    }

    public T LogSurvivalFunction(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (T.IsNegativeInfinity(x))
            return T.Zero;

        if (T.IsPositiveInfinity(x))
            return T.NegativeInfinity;

        if (x == Location)
            return -T.Log(Two);

        var logTail = CalculateLogTail(x);

        return x > Location
            ? logTail
            : LogMath.LogOneMinusExp(logTail);
    }

    public T HazardFunction(T x)
    {
        return T.Exp(LogHazardFunction(x));
    }

    public T LogHazardFunction(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (T.IsInfinity(x))
            return T.NegativeInfinity;

        return LogProbabilityDensity(x) - LogSurvivalFunction(x);
    }

    public T CumulativeHazardFunction(T x)
    {
        return -LogSurvivalFunction(x);
    }

    private T CalculateLogTail(T x)
    {
        return StandardCauchyFunctions.LogTail(LogAbsoluteStandardized(x));
    }

    #endregion

    #region Transformations

    public T Standardize(T x)
    {
        var difference = x - Location;

        if (T.IsInfinity(difference) && T.IsFinite(x))
            return x / Scale - Location / Scale;

        return difference / Scale;
    }

    public T Destandardize(T z)
    {
        return T.FusedMultiplyAdd(Scale, z, Location);
    }

    private T LogAbsoluteStandardized(T x)
    {
        var difference = T.Abs(x - Location);

        if (T.IsPositiveInfinity(difference) && T.IsFinite(x))
        {
            var halfDifference = T.Abs(Half * x - Half * Location);

            return T.Log(halfDifference) + T.Log(Two) - _logScale;
        }

        if (difference == T.Zero)
            return T.NegativeInfinity;

        var standardized = difference / Scale;

        if (T.IsFinite(standardized) && standardized >= T.BitIncrement(T.Zero) && T.IsNormal(standardized))
        {
            return T.Log(standardized);
        }

        return T.Log(difference) - _logScale;
    }

    #endregion

    #region Equality

    public override string ToString()
    {
        return $"Cauchy Distribution [Location = {Location}, Scale = {Scale}]";
    }

    public override bool Equals(object? obj)
    {
        return obj is CauchyDistribution<T> other && Location.Equals(other.Location) && Scale.Equals(other.Scale);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(typeof(CauchyDistribution<T>), Location, Scale);
    }

    #endregion
}