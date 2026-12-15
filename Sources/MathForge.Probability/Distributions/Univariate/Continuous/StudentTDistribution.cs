using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Functions;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Continuous;

namespace MathForge.Distributions.Univariate.Continuous;

[Categories("Distributions", "Univariate", "Continuous", "Unbounded")]
public sealed partial class StudentTDistribution<T>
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
    private static readonly T Two = Numbers<T>.Two;
    private static readonly T Three = Numbers<T>.Three;
    private static readonly T Four = Numbers<T>.Four;

    private static readonly Interval<T> SupportInterval = Interval.Open(T.NegativeInfinity, T.PositiveInfinity);

    private readonly StudentTFunctions _functions;

    public StudentTDistribution() : this(Numbers<T>.Ten) { }

    public StudentTDistribution(T degreesOfFreedom) : this(degreesOfFreedom, T.Zero, T.One) { }

    public StudentTDistribution(T degreesOfFreedom, T location, T scale)
    {
        MathArgumentException.ThrowIfNotFinite(degreesOfFreedom);
        MathArgumentException.ThrowIfNegativeOrZero(degreesOfFreedom);

        MathArgumentException.ThrowIfNotFinite(location);

        MathArgumentException.ThrowIfNotFinite(scale);
        MathArgumentException.ThrowIfNegativeOrZero(scale);

        DegreesOfFreedom = degreesOfFreedom;
        Location = location;
        Scale = scale;

        _functions = new StudentTFunctions(double.CreateChecked(degreesOfFreedom), double.CreateChecked(location), double.CreateChecked(scale));

        Moments = _functions.Moments.ConvertTo<T>();
        ModalSet = new SingletonModalSet<T>(Location);
    }

    public T DegreesOfFreedom { get; }

    public T Location { get; }

    public T Scale { get; }

    public bool HasFiniteMean => DegreesOfFreedom > T.One;

    public bool HasFiniteVariance => DegreesOfFreedom > Two;

    public bool HasFiniteSkewness => DegreesOfFreedom > Three;

    public bool HasFiniteKurtosis => DegreesOfFreedom > Four;

    public bool IsStandard => Location == T.Zero && Scale == T.One;

    public bool IsCauchy => DegreesOfFreedom == T.One;

    #region Characteristics

    public T Minimum => T.NegativeInfinity;

    public T Maximum => T.PositiveInfinity;

    public T Mean => Moments.Mean;

    public override T Median => Location;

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

        var sample = StudentTSampler.Sample(random, _functions.DegreesOfFreedom);

        return T.CreateSaturating(_functions.Destandardize(sample));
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
            return Location;

        return T.CreateSaturating(_functions.Quantile(double.CreateChecked(p)));
    }

    public override T ProbabilityDensity(T x)
    {
        return T.CreateSaturating(
            _functions.ProbabilityDensity(double.CreateChecked(x)));
    }

    public override T LogProbabilityDensity(T x)
    {
        return T.CreateSaturating(
            _functions.LogProbabilityDensity(double.CreateChecked(x)));
    }

    public override T CumulativeDistribution(T x)
    {
        return T.CreateSaturating(
            _functions.CumulativeDistribution(double.CreateChecked(x)));
    }

    public T LogCumulativeDistribution(T x)
    {
        return T.CreateSaturating(
            _functions.LogCumulativeDistribution(double.CreateChecked(x)));
    }

    #endregion

    #region Reliability

    public T SurvivalFunction(T x)
    {
        return T.CreateSaturating(
            _functions.SurvivalFunction(double.CreateChecked(x)));
    }

    public T LogSurvivalFunction(T x)
    {
        return T.CreateSaturating(
            _functions.LogSurvivalFunction(double.CreateChecked(x)));
    }

    public T HazardFunction(T x)
    {
        return T.CreateSaturating(
            _functions.HazardFunction(double.CreateChecked(x)));
    }

    public T LogHazardFunction(T x)
    {
        return T.CreateSaturating(
            _functions.LogHazardFunction(double.CreateChecked(x)));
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

    #region Transformations

    public T Standardize(T x)
    {
        return T.CreateSaturating(_functions.Standardize(double.CreateChecked(x)));
    }

    public T Destandardize(T z)
    {
        return T.CreateSaturating(_functions.Destandardize(double.CreateChecked(z)));
    }

    #endregion

    #region Equality

    public override string ToString()
    {
        return $"Student T Distribution [DegreesOfFreedom = {DegreesOfFreedom}, Location = {Location}, Scale = {Scale}]";
    }

    public override bool Equals(object? obj)
    {
        return obj is StudentTDistribution<T> other
               && DegreesOfFreedom.Equals(other.DegreesOfFreedom)
               && Location.Equals(other.Location)
               && Scale.Equals(other.Scale);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(typeof(StudentTDistribution<T>), DegreesOfFreedom, Location, Scale);
    }

    #endregion
}