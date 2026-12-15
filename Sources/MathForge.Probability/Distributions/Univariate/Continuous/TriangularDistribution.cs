using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.GeneratingFunctions;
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

namespace MathForge.Distributions.Univariate.Continuous;

[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
public sealed partial class TriangularDistribution<T>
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
    private static readonly T Half = Fractions<T>.Half;

    private readonly TriangularFunctions _functions;

    public TriangularDistribution() : this(T.Zero, T.CreateChecked(10), Numbers<T>.Five) { }

    public TriangularDistribution(T minimum, T maximum, T mode)
    {
        MathArgumentException.ThrowIfNotFinite(minimum);

        MathArgumentException.ThrowIfNotFinite(maximum);
        MathArgumentException.ThrowIfLessThanOrEqual(maximum, minimum);

        MathArgumentException.ThrowIfNotFinite(mode);
        MathArgumentException.ThrowIfNotInRange(mode, Interval.Closed(minimum, maximum));

        Minimum = minimum;
        Maximum = maximum;
        Mode = mode;

        _functions = new TriangularFunctions(
            double.CreateChecked(minimum),
            double.CreateChecked(maximum),
            double.CreateChecked(mode));

        Moments = _functions.Moments.ConvertTo<T>();

        Support = Interval.Closed(minimum, maximum);
        ModalSet = new SingletonModalSet<T>(mode);
    }

    public T Minimum { get; }

    public T Maximum { get; }

    public T Mode { get; }

    public T Width => T.CreateSaturating(_functions.Width);

    public T ModeProbability => T.CreateSaturating(_functions.ModeProbability);

    public T ComplementaryModeProbability => T.CreateSaturating(_functions.ComplementaryModeProbability);

    public bool IsSymmetric => _functions.IsSymmetric;

    public bool IsIncreasing => Mode == Maximum;

    public bool IsDecreasing => Mode == Minimum;

    #region Characteristics

    public T Mean => Moments.Mean;

    public override T Median => IsSymmetric ? Mode : Quantile(Half);

    public T Variance => Moments.Variance;

    public T StandardDeviation => T.CreateSaturating(_functions.StandardDeviation);

    public T Skewness => Moments.Skewness;

    public T ExcessKurtosis => Moments.ExcessKurtosis;

    public T Kurtosis => Moments.Kurtosis;

    public T DifferentialEntropy => T.CreateSaturating(_functions.DifferentialEntropy);

    public T PeakDensity => T.CreateSaturating(_functions.PeakDensity);

    public T LeftSlope => T.CreateSaturating(_functions.LeftSlope);

    public T RightSlope => T.CreateSaturating(_functions.RightSlope);

    public UnivariateMoments<T> Moments { get; }

    public Interval<T> Support { get; }

    public IModalSet<T> ModalSet { get; }

    public bool Contains(T value) => Support.Contains(value);

    #endregion

    #region Sampling

    public override T Sample(IRandom random)
    {
        ArgumentNullException.ThrowIfNull(random);

        return T.CreateSaturating(_functions.Quantile(random.NextDouble()));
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
            return Mode;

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
        return $"Triangular Distribution [Minimum = {Minimum}, Maximum = {Maximum}, Mode = {Mode}]";
    }

    public override bool Equals(object? obj)
    {
        return obj is TriangularDistribution<T> other && Minimum.Equals(other.Minimum) && Maximum.Equals(other.Maximum) && Mode.Equals(other.Mode);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(typeof(TriangularDistribution<T>), Minimum, Maximum, Mode);
    }

    #endregion
}