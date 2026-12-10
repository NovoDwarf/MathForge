using System.Numerics;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Functions;
using MathForge.Functions.Gamma;
using MathForge.Functions.PhaseType;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Continuous;

namespace MathForge.Distributions.Univariate.Continuous;

[Categories("Distributions", "Univariate", "Continuous", "Semibounded", "PhaseType")]
public sealed partial class HypoexponentialDistribution<T>
    : ContinuousDistribution<T>,
      IUnivariateMoments<T>,
      IRawMoments<T>,
      ICentralMoments<T>,
      IStandardizedMoments<T>,
      IIntervalSupport<T>,
      IModalDistribution<T>,
      IHazardFunction<T>,
      ILogMomentGeneratingFunction<T>,
      ICumulants<T>
    where T : IFloatingPointIeee754<T>
{
    private static readonly Interval<T> SupportInterval = Interval.ClosedOpen(T.Zero, T.PositiveInfinity);

    private readonly HypoexponentialDistributionFunctions _functions;

    private readonly Lazy<IModalSet<T>> _modalSet;

    public HypoexponentialDistribution() : this([Numbers<T>.Two, Numbers<T>.Half]) { }

    public HypoexponentialDistribution(IReadOnlyList<T> rates)
    {
        ArgumentNullException.ThrowIfNull(rates);

        MathArgumentException.ThrowIfZero(rates.Count);

        _functions = new HypoexponentialDistributionFunctions([.. rates.Select(double.CreateChecked)]);

        Moments = _functions.Moments.ConvertTo<T>();

        Rates = Array.AsReadOnly([.. _functions.Rates.Select(T.CreateChecked)]);

        _modalSet = new Lazy<IModalSet<T>>(() => new SingletonModalSet<T>(Mode));
    }

    public IReadOnlyList<T> Rates { get; }

    public int StageCount => _functions.StageCount;

    public T MinimumRate => T.CreateChecked(_functions.MinimumRate);

    public T MaximumRate => T.CreateChecked(_functions.MaximumRate);

    public bool IsExponential => _functions.IsExponential;

    public bool IsErlang => _functions.IsErlang;

    #region Characteristics

    public T Minimum => T.Zero;

    public T Maximum => T.PositiveInfinity;

    public T Mean => Moments.Mean;

    public override T Median => T.CreateSaturating(_functions.Median);

    public T Mode => T.CreateSaturating(_functions.Mode);

    public T Variance => Moments.Variance;

    public T StandardDeviation => T.CreateSaturating(_functions.StandardDeviation);

    public T Skewness => Moments.Skewness;

    public T ExcessKurtosis => Moments.ExcessKurtosis;

    public T Kurtosis => Moments.Kurtosis;

    public T CoefficientOfVariation => T.CreateSaturating(_functions.CoefficientOfVariation);

    public UnivariateMoments<T> Moments { get; }

    public Interval<T> Support => SupportInterval;

    public IModalSet<T> ModalSet => _modalSet.Value;

    public bool Contains(T value) => Support.Contains(value);

    #endregion

    #region Sampling

    public override T Sample(IRandom random)
    {
        ArgumentNullException.ThrowIfNull(random);

        return T.CreateSaturating(HypoexponentialSampler.Sample(random, _functions.Rates, IsErlang));
    }

    #endregion

    #region Probability Functions

    public override T Quantile(T p)
    {
        ValidateProbability(p);

        if (p == T.Zero)
            return Minimum;

        if (p == T.One)
            return Maximum;

        return T.CreateSaturating(_functions.Quantile(double.CreateChecked(p)));
    }

    public override T ProbabilityDensity(T x)
    {
        return T.CreateSaturating(_functions.ProbabilityDensity(double.CreateChecked(x)));
    }

    public override T LogProbabilityDensity(T x)
    {
        return T.CreateSaturating(_functions.LogProbabilityDensity(double.CreateChecked(x)));
    }

    public override T CumulativeDistribution(T x)
    {
        return T.CreateSaturating(_functions.CumulativeDistribution(double.CreateChecked(x)));
    }

    public T LogCumulativeDistribution(T x)
    {
        return T.CreateSaturating(_functions.LogCumulativeDistribution(double.CreateChecked(x)));
    }

    #endregion

    #region Reliability

    public T SurvivalFunction(T x)
    {
        return T.CreateSaturating(_functions.SurvivalFunction(double.CreateChecked(x)));
    }

    public T LogSurvivalFunction(T x)
    {
        return T.CreateSaturating(_functions.LogSurvivalFunction(double.CreateChecked(x)));
    }

    public T HazardFunction(T x)
    {
        return T.CreateSaturating(_functions.HazardFunction(double.CreateChecked(x)));
    }

    public T LogHazardFunction(T x)
    {
        return T.CreateSaturating(_functions.LogHazardFunction(double.CreateChecked(x)));
    }

    public T CumulativeHazardFunction(T x)
    {
        return -LogSurvivalFunction(x);
    }

    #endregion

    #region Moments

    public T RawMoment(int order)
    {
        return T.CreateSaturating(_functions.RawMoment(order));
    }

    public T CentralMoment(int order)
    {
        return T.CreateSaturating(_functions.CentralMoment(order));
    }

    public T StandardizedMoment(int order)
    {
        return T.CreateSaturating(_functions.StandardizedMoment(order));
    }

    public T Cumulant(int order)
    {
        return T.CreateSaturating(_functions.Cumulant(order));
    }

    #endregion

    #region Generating Functions

    public T MomentGeneratingFunction(T t)
    {
        return T.CreateSaturating(_functions.MomentGeneratingFunction(double.CreateChecked(t)));
    }

    public T LogMomentGeneratingFunction(T t)
    {
        return T.CreateSaturating(_functions.LogMomentGeneratingFunction(double.CreateChecked(t)));
    }

    #endregion

    #region Equality

    public override string ToString()
    {
        return $"Hypoexponential Distribution [Rates = [{string.Join(", ", Rates)}]]";
    }

    public override bool Equals(object? obj)
    {
        return obj is HypoexponentialDistribution<T> other && _functions.Rates.SequenceEqual(other._functions.Rates);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();

        hash.Add(typeof(HypoexponentialDistribution<T>));

        foreach (var rate in _functions.Rates)
            hash.Add(rate);

        return hash.ToHashCode();
    }

    #endregion
}