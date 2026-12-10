using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Functions;
using MathForge.Functions.Normal;
using MathForge.Intervals;
using MathForge.Numerical.Functions.Specials.Error;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Continuous;

namespace MathForge.Distributions.Univariate.Continuous;

[Categories("Distributions", "Univariate", "Continuous", "Semibounded")]
public sealed partial class LevyDistribution<T>
    : ContinuousDistribution<T>,
      IUnivariateMoments<T>,
      IIntervalSupport<T>,
      IModalDistribution<T>,
      IHazardFunction<T>,
      IDifferentialEntropy<T>
    where T : IFloatingPointIeee754<T>
{
    private static readonly T Half = Numbers<T>.Half;

    private readonly LevyFunctions _functions;

    public LevyDistribution() : this(T.Zero, T.One) { }

    public LevyDistribution(T location, T scale)
    {
        MathArgumentException.ThrowIfNotFinite(location);

        MathArgumentException.ThrowIfNotFinite(scale);
        MathArgumentException.ThrowIfNegativeOrZero(scale);

        Location = location;
        Scale = scale;

        _functions = new LevyFunctions(double.CreateChecked(location), double.CreateChecked(scale));
        Moments = _functions.Moments.ConvertTo<T>();

        Support = Interval.ClosedOpen(Location, T.PositiveInfinity);
        ModalSet = new SingletonModalSet<T>(T.CreateSaturating(_functions.Mode));
    }

    public T Location { get; }

    public T Scale { get; }

    public bool IsStandard => Location == T.Zero && Scale == T.One;

    public bool HasFiniteMean => false;

    public bool HasFiniteVariance => false;

    #region Characteristics

    public T Minimum => Location;

    public T Maximum => T.PositiveInfinity;

    public T Mean => Moments.Mean;

    public override T Median => T.CreateSaturating(_functions.Median);

    public T Mode => T.CreateSaturating(_functions.Mode);

    public T Variance => Moments.Variance;

    public T StandardDeviation => T.PositiveInfinity;

    public T Skewness => Moments.Skewness;

    public T ExcessKurtosis => Moments.ExcessKurtosis;

    public T Kurtosis => Moments.Kurtosis;

    public T DifferentialEntropy => T.CreateSaturating(_functions.DifferentialEntropy);

    public UnivariateMoments<T> Moments { get; }

    public Interval<T> Support { get; }

    public IModalSet<T> ModalSet { get; }

    public bool Contains(T value) => Support.Contains(value);

    #endregion

    #region Sampling

    public override T Sample(IRandom random)
    {
        ArgumentNullException.ThrowIfNull(random);

        return LevySampler.Sample(random, Location, Scale);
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

    #region Equality

    public override string ToString()
    {
        return $"Levy Distribution [Location = {Location}, Scale = {Scale}]";
    }

    public override bool Equals(object? obj)
    {
        return obj is LevyDistribution<T> other && Location.Equals(other.Location) && Scale.Equals(other.Scale);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(typeof(LevyDistribution<T>), Location, Scale);
    }

    #endregion
}