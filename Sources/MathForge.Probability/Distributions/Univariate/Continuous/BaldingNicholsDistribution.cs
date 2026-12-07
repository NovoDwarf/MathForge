using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous;

[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
public sealed partial class BaldingNicholsDistribution<T>
    : ContinuousDistribution<T>,
      IUnivariateMoments<T>,
      IRawMoments<T>,
      ICentralMoments<T>,
      IStandardizedMoments<T>,
      IIntervalSupport<T>,
      IModalDistribution<T>,
      IHazardFunction<T>,
      IDifferentialEntropy<T>
    where T : IFloatingPointIeee754<T>
{
    private static readonly Interval<T> SupportInterval =
        Interval.Closed(T.Zero, T.One);

    private readonly BetaDistribution<T> _distribution;

    public BaldingNicholsDistribution()
        : this(Numbers<T>.Half, T.CreateChecked(0.1))
    { }

    public BaldingNicholsDistribution(T p, T fst)
    {
        MathArgumentException.ThrowIfNotFinite(p);
        MathArgumentException.ThrowIfNotFinite(fst);

        MathArgumentException.ThrowIfNotInRange(p, Interval.Open(T.Zero, T.One));
        MathArgumentException.ThrowIfNotInRange(fst, Interval.Open(T.Zero, T.One));

        P = p;
        Fst = fst;

        var concentration = (T.One - fst) / fst;

        Alpha = p * concentration;
        Beta = (T.One - p) * concentration;

        _distribution = new BetaDistribution<T>(Alpha, Beta);
    }

    public T P { get; }

    public T Fst { get; }

    public T Alpha { get; }

    public T Beta { get; }

    public T Concentration => (T.One - Fst) / Fst;

    public bool IsUniform => _distribution.IsUniform;

    public bool IsSymmetric => P == Numbers<T>.Half;

    #region Characteristics

    public T Minimum => T.Zero;

    public T Maximum => T.One;

    public T Mean => P;

    public override T Median => _distribution.Median;

    public T Variance => P * (T.One - P) * Fst;

    public T StandardDeviation =>
        T.Sqrt(P) * T.Sqrt(T.One - P) * T.Sqrt(Fst);

    public T Skewness => _distribution.Skewness;

    public T ExcessKurtosis => _distribution.ExcessKurtosis;

    public T Kurtosis => _distribution.Kurtosis;

    public T DifferentialEntropy => _distribution.DifferentialEntropy;

    public Interval<T> Support => SupportInterval;

    public IModalSet<T> ModalSet => _distribution.ModalSet;

    public UnivariateMoments<T> Moments =>
        new(Mean, Variance, Skewness, ExcessKurtosis);

    public bool Contains(T value) => Support.Contains(value);

    #endregion

    #region Sampling

    public override T Sample(IRandom random)
    {
        return _distribution.Sample(random);
    }

    #endregion

    #region Probability Functions

    public override T Quantile(T p)
    {
        return _distribution.Quantile(p);
    }

    public override T ProbabilityDensity(T x)
    {
        return _distribution.ProbabilityDensity(x);
    }

    public override T LogProbabilityDensity(T x)
    {
        return _distribution.LogProbabilityDensity(x);
    }

    public override T CumulativeDistribution(T x)
    {
        return _distribution.CumulativeDistribution(x);
    }

    public T LogCumulativeDistribution(T x)
    {
        return _distribution.LogCumulativeDistribution(x);
    }

    #endregion

    #region Reliability

    public T SurvivalFunction(T x)
    {
        return _distribution.SurvivalFunction(x);
    }

    public T LogSurvivalFunction(T x)
    {
        return _distribution.LogSurvivalFunction(x);
    }

    public T HazardFunction(T x)
    {
        return _distribution.HazardFunction(x);
    }

    public T LogHazardFunction(T x)
    {
        return _distribution.LogHazardFunction(x);
    }

    public T CumulativeHazardFunction(T x)
    {
        return _distribution.CumulativeHazardFunction(x);
    }

    #endregion

    #region Moments

    public T RawMoment(int order)
    {
        return _distribution.RawMoment(order);
    }

    public T CentralMoment(int order)
    {
        return _distribution.CentralMoment(order);
    }

    public T StandardizedMoment(int order)
    {
        return _distribution.StandardizedMoment(order);
    }

    #endregion

    #region Equality

    public override string ToString()
    {
        return $"Balding-Nichols Distribution [P = {P}, Fst = {Fst}]";
    }

    public override bool Equals(object? obj)
    {
        return obj is BaldingNicholsDistribution<T> other && P.Equals(other.P) && Fst.Equals(other.Fst);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(typeof(BaldingNicholsDistribution<T>), P, Fst);
    }

    #endregion
}