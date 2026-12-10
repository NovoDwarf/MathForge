using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Functions.Normal;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Continuous;

namespace MathForge.Distributions.Univariate.Continuous;

[Categories("Distributions", "Univariate", "Continuous", "Semibounded")]
public sealed partial class LogNormalDistribution<T> : ContinuousDistribution<T>,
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
    private static readonly T Half = Numbers<T>.Half;
    private static readonly Interval<T> SupportInterval = Interval.ClosedOpen(T.Zero, T.PositiveInfinity);

    private readonly LogNormalFunctions _functions;

    public LogNormalDistribution() : this(T.Zero, T.One) { }

    public LogNormalDistribution(T location, T scale)
    {
        MathArgumentException.ThrowIfNotFinite(location);

        MathArgumentException.ThrowIfNotFinite(scale);
        MathArgumentException.ThrowIfNegativeOrZero(scale);

        Location = location;
        Scale = scale;

        _functions = new LogNormalFunctions(double.CreateChecked(location), double.CreateChecked(scale));

        Moments = _functions.Moments.ConvertTo<T>();
        ModalSet = new SingletonModalSet<T>(T.CreateSaturating(_functions.Mode));
    }

    public T Location { get; }

    public T Scale { get; }

    public bool IsStandard => Location == T.Zero && Scale == T.One;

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

    public T GeometricMean => Median;

    public T GeometricStandardDeviation => T.CreateSaturating(_functions.GeometricStandardDeviation);

    public T HarmonicMean => T.CreateSaturating(_functions.HarmonicMean);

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

        return LogNormalSampler.Sample(random, Location, Scale);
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

        return T.CreateSaturating(_functions.Quantile(double.CreateChecked(p)));
    }

    public override T ProbabilityDensity(T x)
    {
        return T.CreateSaturating(
            _functions.ProbabilityDensity(double.CreateChecked(x)));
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

    #region Equality

    public override string ToString()
    {
        return $"LogNormal Distribution [Location = {Location}, Scale = {Scale}]";
    }

    public override bool Equals(object? obj)
    {
        return obj is LogNormalDistribution<T> other
               && Location.Equals(other.Location)
               && Scale.Equals(other.Scale);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(typeof(LogNormalDistribution<T>), Location, Scale);
    }

    #endregion
}