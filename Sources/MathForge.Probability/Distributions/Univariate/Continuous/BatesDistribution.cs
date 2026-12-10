using System.Numerics;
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
using MathForge.Sampling;

namespace MathForge.Distributions.Univariate.Continuous;

[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
public sealed partial class BatesDistribution<T>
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
    private static readonly T Half = Numbers<T>.Half;
    private static readonly Interval<T> SupportInterval = Interval.Closed(T.Zero, T.One);

    private readonly BatesFunctions _functions;

    public BatesDistribution() : this(1) { }

    public BatesDistribution(int n)
    {
        MathArgumentException.ThrowIfNegativeOrZero(n);

        N = n;

        _functions = new BatesFunctions(n);
        Moments = _functions.Moments.ConvertTo<T>();

        ModalSet = IsUniform
            ? new IntervalModalSet<T>(Support)
            : new SingletonModalSet<T>(Half);
    }

    public int N { get; }

    public bool IsUniform => N == 1;

    #region Characteristics

    public T Minimum => T.Zero;

    public T Maximum => T.One;

    public T Mean => Half;

    public override T Median => Half;

    public T Variance => Moments.Variance;

    public T StandardDeviation => T.CreateSaturating(_functions.StandardDeviation);

    public T Skewness => Moments.Skewness;

    public T ExcessKurtosis => Moments.ExcessKurtosis;

    public T Kurtosis => Moments.Kurtosis;

    public UnivariateMoments<T> Moments { get; }

    public Interval<T> Support => SupportInterval;

    public IModalSet<T> ModalSet { get; }

    public bool Contains(T value) => Support.Contains(value);

    #endregion

    #region Sampling

    public override T Sample(IRandom random)
    {
        ArgumentNullException.ThrowIfNull(random);

        if (IsUniform)
            return random.NextFloatingPoint<T>();

        return T.CreateSaturating(IrwinHallSampler.Sample<double>(random, N) / N);
    }

    #endregion

    #region Probability Functions

    public override T Quantile(T p)
    {
        ValidateProbability(p);

        if (p == T.Zero || p == T.One || IsUniform)
            return p;

        if (p == Half)
            return Half;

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
        return $"Bates Distribution [N = {N}]";
    }

    public override bool Equals(object? obj)
    {
        return obj is BatesDistribution<T> other && N == other.N;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(typeof(BatesDistribution<T>), N);
    }

    #endregion
}