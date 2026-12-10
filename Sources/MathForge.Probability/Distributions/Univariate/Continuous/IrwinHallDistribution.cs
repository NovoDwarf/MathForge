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
public sealed partial class IrwinHallDistribution<T>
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

    private readonly IrwinHallFunctions _functions;
    private readonly UnivariateMoments<T> _moments;

    public IrwinHallDistribution() : this(1) { }

    public IrwinHallDistribution(int n)
    {
        MathArgumentException.ThrowIfNegativeOrZero(n);

        var maximum = T.CreateSaturating(n);

        if (!T.IsFinite(maximum) || double.CreateChecked(maximum) != n)
            throw new ArgumentOutOfRangeException(nameof(n), "N cannot be represented exactly by the numeric type.");

        N = n;
        Maximum = maximum;

        _functions = new IrwinHallFunctions(n);
        _moments = _functions.Moments.ConvertTo<T>();

        Support = Interval.Closed(T.Zero, Maximum);

        ModalSet = IsUniform
            ? new IntervalModalSet<T>(Support)
            : new SingletonModalSet<T>(Mean);
    }

    public int N { get; }

    public bool IsUniform => N == 1;

    #region Characteristics

    public T Minimum => T.Zero;

    public T Maximum { get; }

    public T Mean => _moments.Mean;

    public override T Median => Mean;

    public T Variance => _moments.Variance;

    public T StandardDeviation => T.CreateSaturating(_functions.StandardDeviation);

    public T Skewness => _moments.Skewness;

    public T ExcessKurtosis => _moments.ExcessKurtosis;

    public T Kurtosis => _moments.Kurtosis;

    public UnivariateMoments<T> Moments => _moments;

    public Interval<T> Support { get; }

    public IModalSet<T> ModalSet { get; }

    public bool Contains(T value) => Support.Contains(value);

    #endregion

    #region Sampling

    public override T Sample(IRandom random)
    {
        ArgumentNullException.ThrowIfNull(random);

        return IsUniform 
            ? random.NextFloatingPoint<T>() 
            : IrwinHallSampler.Sample<T>(random, N);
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

        if (IsUniform)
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
        return $"Irwin-Hall Distribution [N = {N}]";
    }

    public override bool Equals(object? obj)
    {
        return obj is IrwinHallDistribution<T> other && N == other.N;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(typeof(IrwinHallDistribution<T>), N);
    }

    #endregion
}