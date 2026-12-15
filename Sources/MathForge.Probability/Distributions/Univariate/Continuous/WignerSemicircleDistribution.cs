using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Functions;
using MathForge.Functions.Wigner;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Continuous;

namespace MathForge.Distributions.Univariate.Continuous;

[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
public sealed partial class WignerSemicircleDistribution<T>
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
    private static readonly IModalSet<T> ZeroModalSet = new SingletonModalSet<T>(T.Zero);

    private readonly WignerSemicircleDistributionFunctions _functions;

    public WignerSemicircleDistribution() : this(T.One) { }

    public WignerSemicircleDistribution(T radius)
    {
        MathArgumentException.ThrowIfNotFinite(radius);
        MathArgumentException.ThrowIfNegativeOrZero(radius);

        Radius = radius;

        _functions = new WignerSemicircleDistributionFunctions(double.CreateChecked(radius));

        Moments = _functions.Moments.ConvertTo<T>();
        Support = Interval.Closed(-Radius, Radius);
    }

    public T Radius { get; }

    public bool IsStandard => Radius == T.One;

    public bool IsSymmetric => true;

    #region Characteristics

    public T Minimum => -Radius;

    public T Maximum => Radius;

    public T Mean => T.Zero;

    public override T Median => T.Zero;

    public T Mode => T.Zero;

    public T Variance => Moments.Variance;

    public T StandardDeviation => T.CreateSaturating(_functions.StandardDeviation);

    public T Skewness => Moments.Skewness;

    public T ExcessKurtosis => Moments.ExcessKurtosis;

    public T Kurtosis => Moments.Kurtosis;

    public T PeakDensity => T.CreateSaturating(_functions.PeakDensity);

    public T DifferentialEntropy => T.CreateSaturating(_functions.DifferentialEntropy);

    public UnivariateMoments<T> Moments { get; }

    public Interval<T> Support { get; }

    public IModalSet<T> ModalSet => ZeroModalSet;

    public bool Contains(T value) => Support.Contains(value);

    #endregion

    #region Sampling

    public override T Sample(IRandom random)
    {
        ArgumentNullException.ThrowIfNull(random);

        return WignerSemicircleSampler.Sample(random, Radius);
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
            return T.Zero;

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

    #region Numerical Functions

    public T Normalize(T x)
    {
        return x / Radius;
    }

    public T Denormalize(T x)
    {
        return x * Radius;
    }

    #endregion

    #region Equality

    public override string ToString()
    {
        return $"Wigner Semicircle Distribution [Radius = {Radius}]";
    }

    public override bool Equals(object? obj)
    {
        return obj is WignerSemicircleDistribution<T> other && Radius.Equals(other.Radius);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(typeof(WignerSemicircleDistribution<T>), Radius);
    }

    #endregion
}