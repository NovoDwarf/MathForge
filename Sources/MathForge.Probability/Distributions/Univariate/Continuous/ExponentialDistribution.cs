using System.Numerics;
using MathForge.Characteristics.Dispersion;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Quantilies;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Functions;
using MathForge.Numerical.Functions.Specials.Gamma;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Continuous;

namespace MathForge.Distributions.Univariate.Continuous;

[Categories("Distributions", "Univariate", "Continuous", "Semibounded")]
public sealed partial class ExponentialDistribution<T>
    : ContinuousDistribution<T>,
      IUnivariateMoments<T>,
      IRawMoments<T>,
      ICentralMoments<T>,
      IStandardizedMoments<T>,
      ICumulants<T>,
      ILowerBoundedSupport<T>,
      IMode<T>,
      IHazardFunction<T>,
      ILogMomentGeneratingFunction<T>,
      IDifferentialEntropy<T>,
      IQuartiles<T>,
      IMedianAbsoluteDeviation<T>
    where T : IFloatingPointIeee754<T>
{
    private static readonly T Two = Numbers<T>.Two;
    private static readonly T Three = Numbers<T>.Three;
    private static readonly T Six = Numbers<T>.Six;

    private static readonly T LogTwo = T.Log(Two);
    private static readonly T LogThree = T.Log(Three);

    private readonly T _logRate;

    public ExponentialDistribution() : this(T.One) { }

    public ExponentialDistribution(T rate)
    {
        MathArgumentException.ThrowIfNotFinite(rate);
        MathArgumentException.ThrowIfNegativeOrZero(rate);

        Rate = rate;
        Scale = T.One / rate;

        _logRate = T.Log(rate);

        ModalSet = new SingletonModalSet<T>(T.Zero);
    }

    public T Rate { get; }

    public T Scale { get; }

    public bool IsStandard => Rate == T.One;

    public bool IsMemoryless => true;

    #region Characteristics

    public T Minimum => T.Zero;

    public T Maximum => T.PositiveInfinity;

    public T Mean => Scale;

    public override T Median => LogTwo / Rate;

    public T Mode => T.Zero;

    public T Variance => Scale * Scale;

    public T StandardDeviation => Scale;

    public T Skewness => Two;

    public T ExcessKurtosis => Six;

    public T Kurtosis => Six + Three;

    public T DifferentialEntropy => T.One - _logRate;

    public T FirstQuartile => -T.LogP1(-T.CreateChecked(0.25)) / Rate;

    public T ThirdQuartile => Two * LogTwo / Rate;

    public T InterquartileRange => LogThree / Rate;

    public T MedianAbsoluteDeviation => T.Asinh(Numbers<T>.Half) / Rate;

    public IModalSet<T> ModalSet { get; }

    public UnivariateMoments<T> Moments => new(Mean, Variance, Skewness, ExcessKurtosis);

    public bool Contains(T value) => T.IsFinite(value) && value >= T.Zero;

    #endregion

    #region Sampling

    public override T Sample(IRandom random)
    {
        return ExponentialSampler.Sample(random, Rate);
    }

    #endregion

    #region Probability Functions

    public override T Quantile(T p)
    {
        ValidateProbability(p);

        return StandardExponentialFunctions.Quantile(p) / Rate;
    }

    public override T ProbabilityDensity(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (x < T.Zero || T.IsPositiveInfinity(x))
            return T.Zero;

        if (x == T.Zero)
            return Rate;

        return T.Exp(LogProbabilityDensity(x));
    }

    public override T LogProbabilityDensity(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (x < T.Zero || T.IsPositiveInfinity(x))
            return T.NegativeInfinity;

        return _logRate - Standardize(x);
    }

    public override T CumulativeDistribution(T x)
    {
        return StandardExponentialFunctions.CumulativeDistribution(Standardize(x));
    }

    public T LogCumulativeDistribution(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (x <= T.Zero)
            return T.NegativeInfinity;

        var z = Standardize(x);
        
        if (z == T.Zero)
            return _logRate + T.Log(x);

        return StandardExponentialFunctions.LogCumulativeDistribution(z);
    }

    #endregion

    #region Reliability

    public T SurvivalFunction(T x)
    {
        return StandardExponentialFunctions.SurvivalFunction(Standardize(x));
    }

    public T LogSurvivalFunction(T x)
    {
        return StandardExponentialFunctions.LogSurvivalFunction(Standardize(x));
    }

    public T HazardFunction(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        return x < T.Zero ? T.Zero : Rate;
    }

    public T LogHazardFunction(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        return x < T.Zero
            ? T.NegativeInfinity
            : _logRate;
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

        return order switch
        {
            0 => T.One,
            1 => Mean,
            _ => T.CreateSaturating(Math.Exp(StandardExponentialFunctions.LogRawMoment(order) - order * double.CreateChecked(_logRate)))
        };
    }

    public T CentralMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        return order switch
        {
            0 => T.One,
            1 => T.Zero,
            2 => Variance,
            _ => T.CreateSaturating(Math.Exp(StandardExponentialFunctions.LogCentralMoment(order) - order * double.CreateChecked(_logRate)))
        };
    }

    public T StandardizedMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        return T.CreateSaturating(StandardExponentialFunctions.StandardizedMoment(order));
    }

    public T Cumulant(int order)
    {
        MathArgumentException.ThrowIfNegativeOrZero(order);

        return order switch
        {
            1 => Mean,
            2 => Variance,
            _ => T.CreateSaturating(Math.Exp(LogGammaFunction.Calculate(order) - order * double.CreateChecked(_logRate)))
        };
    }

    #endregion

    #region Generating Functions

    public T MomentGeneratingFunction(T t)
    {
        if (T.IsNaN(t))
            return T.NaN;

        if (t >= Rate)
            return T.PositiveInfinity;

        if (T.IsNegativeInfinity(t))
            return T.Zero;

        if (t == T.Zero)
            return T.One;

        return T.Exp(LogMomentGeneratingFunction(t));
    }

    public T LogMomentGeneratingFunction(T t)
    {
        if (T.IsNaN(t))
            return T.NaN;

        if (t >= Rate)
            return T.PositiveInfinity;

        if (T.IsNegativeInfinity(t))
            return T.NegativeInfinity;

        if (t == T.Zero)
            return T.Zero;

        var ratio = t / Rate;

        if (T.IsNegativeInfinity(ratio))
            return _logRate - T.Log(-t);
        
        if (ratio > Numbers<T>.Half)
            return _logRate - T.Log(Rate - t);

        return -T.LogP1(-ratio);
    }

    #endregion

    #region Transformations

    public T Standardize(T x)
    {
        return Rate * x;
    }

    public T Destandardize(T x)
    {
        return x / Rate;
    }

    #endregion

    #region Equality

    public override string ToString()
    {
        return $"Exponential Distribution [Rate = {Rate}]";
    }

    public override bool Equals(object? obj)
    {
        return obj is ExponentialDistribution<T> other && Rate.Equals(other.Rate);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(typeof(ExponentialDistribution<T>), Rate);
    }

    #endregion
}