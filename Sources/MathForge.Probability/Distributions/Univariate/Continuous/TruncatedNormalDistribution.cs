using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Functions.Beta;
using MathForge.Functions.Normal;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Continuous;

namespace MathForge.Distributions.Univariate.Continuous;

[Categories("Distributions", "Univariate", "Continuous", "Truncated")]
public sealed partial class TruncatedNormalDistribution<T>
    : ContinuousDistribution<T>,
      IUnivariateMoments<T>,
      IRawMoments<T>,
      ICentralMoments<T>,
      IStandardizedMoments<T>,
      IIntervalSupport<T>,
      IModalDistribution<T>,
      IHazardFunction<T>,
      IDifferentialEntropy<T>,
      ILogMomentGeneratingFunction<T>,
      ICumulants<T>
    where T : IFloatingPointIeee754<T>
{
    private static readonly T Half = Numbers<T>.Half;

    private readonly TruncatedNormalFunctions _functions;

    public TruncatedNormalDistribution() : this(T.Zero, T.One, T.Zero, T.One) { }

    public TruncatedNormalDistribution(T location, T scale, T minimum, T maximum)
    {
        MathArgumentException.ThrowIfNotFinite(location);

        MathArgumentException.ThrowIfNotFinite(scale);
        MathArgumentException.ThrowIfNegativeOrZero(scale);

        MathArgumentException.ThrowIfIsNaN(minimum);
        MathArgumentException.ThrowIfIsNaN(maximum);
        MathArgumentException.ThrowIfLessThanOrEqual(maximum, minimum);

        Location = location;
        Scale = scale;

        Minimum = minimum;
        Maximum = maximum;

        _functions = new TruncatedNormalFunctions(
            double.CreateChecked(location),
            double.CreateChecked(scale),
            double.CreateChecked(minimum),
            double.CreateChecked(maximum));

        Moments = _functions.Moments.ConvertTo<T>();

        Support = CreateSupport();
        ModalSet = new SingletonModalSet<T>(Mode);
    }

    public T Location { get; }

    public T Scale { get; }

    public T Minimum { get; }

    public T Maximum { get; }

    public T Alpha => T.CreateSaturating(_functions.Alpha);

    public T Beta => T.CreateSaturating(_functions.Beta);

    public T Normalization => T.CreateSaturating(_functions.Normalization);

    public T LogNormalization => T.CreateSaturating(_functions.LogNormalization);

    public bool IsLowerBounded => T.IsFinite(Minimum);

    public bool IsUpperBounded => T.IsFinite(Maximum);

    public bool IsBounded => IsLowerBounded && IsUpperBounded;

    public bool IsUntruncated => !IsLowerBounded && !IsUpperBounded;

    public bool IsStandard => Location == T.Zero && Scale == T.One;

    public bool IsSymmetric => _functions.IsSymmetric;

    #region Characteristics

    public T Mean => Moments.Mean;

    public override T Median => IsSymmetric ? Location : Quantile(Half);

    public T Mode => T.Clamp(Location, Minimum, Maximum);

    public T Variance => Moments.Variance;

    public T StandardDeviation => T.CreateSaturating(_functions.StandardDeviation);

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

        var p = UniformSampler.NextOpenUnit(random);

        return T.CreateSaturating(_functions.Quantile(p));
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

        if (IsSymmetric && p == Half)
            return Location;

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

    #region Support

    private Interval<T> CreateSupport()
    {
        if (IsBounded)
            return Interval.Closed(Minimum, Maximum);

        if (IsLowerBounded)
            return Interval.ClosedOpen(Minimum, Maximum);

        if (IsUpperBounded)
            return Interval.OpenClosed(Minimum, Maximum);

        return Interval.Open(Minimum, Maximum);
    }

    #endregion

    #region Equality

    public override string ToString()
    {
        return $"Truncated Normal Distribution [Location = {Location}, Scale = {Scale}, Min = {Minimum}, Max = {Maximum}]";
    }

    public override bool Equals(object? obj)
    {
        return obj is TruncatedNormalDistribution<T> other
               && Location.Equals(other.Location)
               && Scale.Equals(other.Scale)
               && Minimum.Equals(other.Minimum)
               && Maximum.Equals(other.Maximum);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(typeof(TruncatedNormalDistribution<T>), Location, Scale, Minimum, Maximum);
    }

    #endregion
}