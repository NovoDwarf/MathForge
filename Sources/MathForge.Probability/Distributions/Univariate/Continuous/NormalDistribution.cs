using System.Numerics;
using MathForge.Characteristics.Dispersion;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Quantilies;
using MathForge.Characteristics.Reliability;
using MathForge.Core.Attributes;
using MathForge.Functions.Normal;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Continuous;

namespace MathForge.Distributions.Univariate.Continuous;

[Categories("Distributions", "Univariate", "Continuous", "Unbounded")]
public sealed partial class NormalDistribution<T>
    : ContinuousDistribution<T>,
      IUnivariateMoments<T>,
      IRawMoments<T>,
      ICentralMoments<T>,
      IStandardizedMoments<T>,
      ICumulants<T>,
      IMode<T>,
      IHazardFunction<T>,
      ILogMomentGeneratingFunction<T>,
      IDifferentialEntropy<T>,
      IQuartiles<T>,
      IMedianAbsoluteDeviation<T>
    where T : IFloatingPointIeee754<T>
{
    private static readonly T Half = Numbers<T>.Half;
    private static readonly T Two = Numbers<T>.Two;
    private static readonly T Three = Numbers<T>.Three;

    private readonly double _mean;
    private readonly double _standardDeviation;
    private readonly double _logStandardDeviation;

    public NormalDistribution() : this(T.Zero, T.One) { }

    public NormalDistribution(T mean, T standardDeviation)
    {
        MathArgumentException.ThrowIfNotFinite(mean);

        MathArgumentException.ThrowIfNotFinite(standardDeviation);
        MathArgumentException.ThrowIfNegativeOrZero(standardDeviation);

        Mean = mean;
        StandardDeviation = standardDeviation;

        _mean = double.CreateChecked(mean);
        _standardDeviation = double.CreateChecked(standardDeviation);

        _logStandardDeviation = Math.Log(_standardDeviation);

        ModalSet = new SingletonModalSet<T>(mean);
    }

    public T Mean { get; }

    public T StandardDeviation { get; }

    public bool IsStandard => Mean == T.Zero && StandardDeviation == T.One;

    public bool IsSymmetric => true;

    #region Characteristics

    public T Minimum => T.NegativeInfinity;

    public T Maximum => T.PositiveInfinity;

    public override T Median => Mean;

    public T Mode => Mean;

    public T Variance =>
        StandardDeviation * StandardDeviation;

    public T Skewness => T.Zero;

    public T ExcessKurtosis => T.Zero;

    public T Kurtosis => Three;

    public T DifferentialEntropy => T.CreateSaturating(StandardNormalFunctions.DifferentialEntropy + _logStandardDeviation);

    public T FirstQuartile => DestandardizeCore(-StandardNormalFunctions.UpperQuartile);

    public T ThirdQuartile => DestandardizeCore(StandardNormalFunctions.UpperQuartile);

    public T InterquartileRange => T.CreateSaturating(StandardNormalFunctions.InterquartileRange * _standardDeviation);

    public T MedianAbsoluteDeviation => T.CreateSaturating(StandardNormalFunctions.UpperQuartile * _standardDeviation);

    public IModalSet<T> ModalSet { get; }

    public UnivariateMoments<T> Moments => new(Mean, Variance, Skewness, ExcessKurtosis);

    public bool Contains(T value) => T.IsFinite(value);

    #endregion

    #region Sampling

    public override T Sample(IRandom random)
    {
        return NormalSampler.Sample(random, Mean, StandardDeviation);
    }

    #endregion

    #region Probability Functions

    public override T ProbabilityDensity(T x)
    {
        return T.CreateSaturating(Math.Exp(EvaluateLogDensity(x)));
    }

    public override T LogProbabilityDensity(T x)
    {
        return T.CreateSaturating(
            EvaluateLogDensity(x));
    }

    public override T CumulativeDistribution(T x)
    {
        return T.CreateSaturating(StandardNormalFunctions.CumulativeDistribution(StandardizeCore(x)));
    }

    public T LogCumulativeDistribution(T x)
    {
        return T.CreateSaturating(StandardNormalFunctions.LogCumulativeDistribution(StandardizeCore(x)));
    }

    public override T Quantile(T p)
    {
        ValidateProbability(p);

        if (p == T.Zero)
            return Minimum;

        if (p == T.One)
            return Maximum;

        if (p == Half)
            return Mean;

        var z = StandardNormalFunctions.Quantile(double.CreateChecked(p));

        return DestandardizeCore(z);
    }

    private double EvaluateLogDensity(T x)
    {
        return StandardNormalFunctions.LogProbabilityDensity(StandardizeCore(x)) - _logStandardDeviation;
    }

    #endregion

    #region Reliability

    public T SurvivalFunction(T x)
    {
        return T.CreateSaturating(StandardNormalFunctions.SurvivalFunction(StandardizeCore(x)));
    }

    public T LogSurvivalFunction(T x)
    {
        return T.CreateSaturating(StandardNormalFunctions.LogSurvivalFunction(StandardizeCore(x)));
    }

    public T HazardFunction(T x)
    {
        return T.CreateSaturating(Math.Exp(EvaluateLogHazard(x)));
    }

    public T LogHazardFunction(T x)
    {
        return T.CreateSaturating(EvaluateLogHazard(x));
    }

    public T CumulativeHazardFunction(T x)
    {
        return T.CreateSaturating(-StandardNormalFunctions.LogSurvivalFunction(StandardizeCore(x)));
    }

    private double EvaluateLogHazard(T x)
    {
        return StandardNormalFunctions.LogHazardFunction(StandardizeCore(x)) - _logStandardDeviation;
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
            _ => T.CreateSaturating(NormalMomentFunctions.RawMoment(_mean, _standardDeviation, order))
        };
    }

    public T CentralMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        if (order == 0)
            return T.One;

        if ((order & 1) != 0)
            return T.Zero;

        if (order == 2)
            return Variance;

        var logMoment =
            StandardNormalFunctions.LogCentralMoment(order)
            + order * _logStandardDeviation;

        return T.CreateSaturating(Math.Exp(logMoment));
    }

    public T StandardizedMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        return T.CreateSaturating(StandardNormalFunctions.StandardizedMoment(order));
    }

    public T Cumulant(int order)
    {
        MathArgumentException.ThrowIfNegativeOrZero(order);

        return order switch
        {
            1 => Mean,
            2 => Variance,
            _ => T.Zero
        };
    }

    #endregion

    #region Generating Functions

    public T MomentGeneratingFunction(T t)
    {
        return T.CreateSaturating(Math.Exp(EvaluateLogMgf(t)));
    }

    public T LogMomentGeneratingFunction(T t)
    {
        return T.CreateSaturating(EvaluateLogMgf(t));
    }

    private double EvaluateLogMgf(T t)
    {
        return NormalMomentFunctions.LogMomentGeneratingFunction(_mean, _standardDeviation, double.CreateChecked(t));
    }

    #endregion

    #region Transformations

    public T Standardize(T x)
    {
        return T.CreateSaturating(StandardizeCore(x));
    }

    public T Destandardize(T z)
    {
        return DestandardizeCore(double.CreateChecked(z));
    }

    private double StandardizeCore(T x)
    {
        var value = double.CreateChecked(x);
        var difference = value - _mean;

        if (double.IsInfinity(difference) && double.IsFinite(value))
            return value / _standardDeviation - _mean / _standardDeviation;

        return difference / _standardDeviation;
    }

    private T DestandardizeCore(double z)
    {
        return T.CreateSaturating(Math.FusedMultiplyAdd(_standardDeviation, z, _mean));
    }

    #endregion

    #region Equality

    public override string ToString()
    {
        return $"Normal Distribution [Mean = {Mean}, StdDev = {StandardDeviation}]";
    }

    public override bool Equals(object? obj)
    {
        return obj is NormalDistribution<T> other && Mean.Equals(other.Mean) && StandardDeviation.Equals(other.StandardDeviation);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(typeof(NormalDistribution<T>), Mean, StandardDeviation);
    }

    #endregion
}