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
using MathForge.Distributions;
using MathForge.Functions;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous;

[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
public sealed partial class UniformDistribution<T>
    : ContinuousDistribution<T>,
      IUnivariateMoments<T>,
      IRawMoments<T>,
      ICentralMoments<T>,
      IStandardizedMoments<T>,
      IIntervalSupport<T>,
      IModalDistribution<T>,
      IDifferentialEntropy<T>,
      IQuartiles<T>,
      IMedianAbsoluteDeviation<T>,
      IHazardFunction<T>,
      ILogMomentGeneratingFunction<T>,
      ICumulants<T>
    where T : IFloatingPointIeee754<T>
{
    private static readonly T Half = Numbers<T>.Half;

    private readonly UniformFunctions _functions;

    public UniformDistribution() : this(T.Zero, T.One) { }

    public UniformDistribution(T minimum, T maximum)
    {
        MathArgumentException.ThrowIfNotFinite(minimum);
        MathArgumentException.ThrowIfNotFinite(maximum);
        MathArgumentException.ThrowIfLessThanOrEqual(maximum, minimum);

        Minimum = minimum;
        Maximum = maximum;

        _functions = new UniformFunctions(double.CreateChecked(minimum), double.CreateChecked(maximum));

        Moments = _functions.Moments.ConvertTo<T>();
        Support = Interval.Closed(minimum, maximum);
        ModalSet = new IntervalModalSet<T>(Support);
    }

    public T Minimum { get; }

    public T Maximum { get; }

    public T Width => T.CreateSaturating(_functions.Width);

    public bool IsStandard => Minimum == T.Zero && Maximum == T.One;

    public bool IsSymmetric => true;

    #region Characteristics

    public T Mean => Moments.Mean;

    public override T Median => Mean;

    public T Variance => Moments.Variance;

    public T StandardDeviation => T.CreateSaturating(_functions.StandardDeviation);

    public T Skewness => Moments.Skewness;

    public T ExcessKurtosis => Moments.ExcessKurtosis;

    public T Kurtosis => Moments.Kurtosis;

    public T DifferentialEntropy => T.CreateSaturating(_functions.DifferentialEntropy);

    public T FirstQuartile => T.CreateSaturating(_functions.FirstQuartile);

    public T ThirdQuartile => T.CreateSaturating(_functions.ThirdQuartile);

    public T InterquartileRange => T.CreateSaturating(_functions.InterquartileRange);

    public T MedianAbsoluteDeviation => T.CreateSaturating(_functions.MedianAbsoluteDeviation);

    public UnivariateMoments<T> Moments { get; }

    public Interval<T> Support { get; }

    public IModalSet<T> ModalSet { get; }

    public bool Contains(T value) => Support.Contains(value);

    #endregion

    #region Sampling

    public override T Sample(IRandom random)
    {
        ArgumentNullException.ThrowIfNull(random);

        var u = random.NextFloatingPoint<T>();

        if (IsStandard)
            return u;

        return T.Lerp(Minimum, Maximum, u);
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

        if (IsStandard)
            return p;

        if (p == Half)
            return Mean;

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
        return $"Uniform Distribution [Min = {Minimum}, Max = {Maximum}]";
    }

    public override bool Equals(object? obj)
    {
        return obj is UniformDistribution<T> other
               && Minimum.Equals(other.Minimum)
               && Maximum.Equals(other.Maximum);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(
            typeof(UniformDistribution<T>),
            Minimum,
            Maximum);
    }

    #endregion
}