using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Functions;
using MathForge.Functions.Weibull;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Continuous;

namespace MathForge.Distributions.Univariate.Continuous;

[Categories("Distributions", "Univariate", "Continuous", "Semibounded")]
public sealed partial class WeibullDistribution<T>
    : ContinuousDistribution<T>,
      IUnivariateMoments<T>,
      IRawMoments<T>,
      ICentralMoments<T>,
      IStandardizedMoments<T>,
      IIntervalSupport<T>,
      IModalDistribution<T>,
      IHazardFunction<T>,
      IDifferentialEntropy<T>,
      ICumulants<T>
    where T : IFloatingPointIeee754<T>
{
    private static readonly T Half = Fractions<T>.Half;
    private static readonly Interval<T> SupportInterval = Interval.ClosedOpen(T.Zero, T.PositiveInfinity);

    private readonly WeibullFunctions<T> _functions;

    public WeibullDistribution() : this(T.One, T.One) { }

    public WeibullDistribution(T shape, T scale)
    {
        MathArgumentException.ThrowIfNotFinite(shape);
        MathArgumentException.ThrowIfNegativeOrZero(shape);

        MathArgumentException.ThrowIfNotFinite(scale);
        MathArgumentException.ThrowIfNegativeOrZero(scale);

        Shape = shape;
        Scale = scale;

        _functions = new WeibullFunctions<T>(shape, scale);

        Moments = _functions.Moments.ConvertTo<T>();
        ModalSet = new SingletonModalSet<T>(T.CreateSaturating(_functions.Mode));
    }

    public T Shape { get; }

    public T Scale { get; }

    public bool IsExponential => Shape == T.One;

    public bool IsStandard => Shape == T.One && Scale == T.One;

    public bool IsRayleigh => Shape == Numbers<T>.Two;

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

    public T DifferentialEntropy => T.CreateSaturating(_functions.DifferentialEntropy);

    public UnivariateMoments<T> Moments { get; }

    public Interval<T> Support => SupportInterval;

    public IModalSet<T> ModalSet { get; }

    public bool Contains(T value) => Support.Contains(value);

    #endregion

    #region Sampling

    public override T Sample(IRandom random)
    {
        ArgumentNullException.ThrowIfNull(random);
        return WeibullSampler.Sample(random, Shape, Scale);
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

        if (p == Half)
            return Median;

        return T.CreateSaturating(_functions.Quantile(p));
    }

    public override T ProbabilityDensity(T x) 
        => T.CreateSaturating(_functions.ProbabilityDensity(x));

    public override T LogProbabilityDensity(T x)
        => T.CreateSaturating(_functions.LogProbabilityDensity(x));

    public override T CumulativeDistribution(T x)
        => T.CreateSaturating(_functions.CumulativeDistribution(x));

    public override T LogCumulativeDistribution(T x)
        => T.CreateSaturating(_functions.LogCumulativeDistribution(x));

    #endregion

    #region Reliability

    public T SurvivalFunction(T x) 
        => T.CreateSaturating(_functions.SurvivalFunction(x));

    public T LogSurvivalFunction(T x) 
        => T.CreateSaturating(_functions.LogSurvivalFunction(x));

    public T HazardFunction(T x) 
        => T.CreateSaturating(_functions.HazardFunction(x));

    public T LogHazardFunction(T x) 
        => T.CreateSaturating(_functions.LogHazardFunction(x));

    public T CumulativeHazardFunction(T x) 
        => T.CreateSaturating(_functions.CumulativeHazardFunction(x));

    #endregion

    #region Moments

    public T RawMoment(int order) 
        => T.CreateSaturating(_functions.RawMoment(order));

    public T CentralMoment(int order)
        => T.CreateSaturating(_functions.CentralMoment(order));

    public T StandardizedMoment(int order) 
        => T.CreateSaturating(_functions.StandardizedMoment(order));

    public T Cumulant(int order)
        => T.CreateSaturating(_functions.Cumulant(order));

    #endregion

    #region Equality

    public override string ToString()
        => $"Weibull Distribution [Shape = {Shape}, Scale = {Scale}]";

    public override bool Equals(object? obj)
        => obj is WeibullDistribution<T> other && Shape.Equals(other.Shape) && Scale.Equals(other.Scale);

    public override int GetHashCode() 
        => HashCode.Combine(typeof(WeibullDistribution<T>), Shape, Scale);

    #endregion
}