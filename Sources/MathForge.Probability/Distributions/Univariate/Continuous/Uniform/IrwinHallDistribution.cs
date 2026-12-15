using System.Numerics;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Functions.Uniform;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Continuous;

namespace MathForge.Distributions.Univariate.Continuous.Uniform;

[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
[UsedImplicitly]
public sealed class IrwinHallDistribution<T> : ContinuousDistribution<T>,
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
    private static readonly T Half = Fractions<T>.Half;

    private readonly IrwinHallFunctions _functions;

    public IrwinHallDistribution() : this(1) { }

    public IrwinHallDistribution(int n)
    {
        MathArgumentException.ThrowIfNegativeOrZero(n);

        var maximum = T.CreateSaturating(n);

        MathArgumentException.ThrowIfNotFinite(maximum);
        MathArgumentException.ThrowIfNotEquals(double.CreateChecked(maximum), n);

        N = n;
        Maximum = maximum;

        _functions = new IrwinHallFunctions(n);
        Moments = _functions.Moments.ConvertTo<T>();

        Support = Interval.Closed(T.Zero, Maximum);
        ModalSet = IsUniform ? new IntervalModalSet<T>(Support) : new SingletonModalSet<T>(Mean);
    }

    public int N { get; }

    public bool IsUniform => N == 1;

    #region Characteristics

    public T Minimum => T.Zero;

    public T Maximum { get; }

    public T Mean => Moments.Mean;

    public override T Median => Mean;

    public T Variance => Moments.Variance;

    public T StandardDeviation => T.CreateSaturating(_functions.StandardDeviation);

    public T Skewness => Moments.Skewness;

    public T ExcessKurtosis => Moments.ExcessKurtosis;

    public T Kurtosis => Moments.Kurtosis;

    public UnivariateMoments<T> Moments { get; }

    public Interval<T> Support { get; }

    public IModalSet<T> ModalSet { get; }

    public bool Contains(T value) => Support.Contains(value);

    #endregion

    #region Sampling

    public override T Sample(IRandom random)
        => IsUniform ? random.NextFloatingPoint<T>() : IrwinHallSampler.Sample<T>(random, N);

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
        => T.CreateSaturating(_functions.ProbabilityDensity(double.CreateChecked(x)));

    public override T LogProbabilityDensity(T x) 
        => T.CreateSaturating(_functions.LogProbabilityDensity(double.CreateChecked(x)));

    public override T CumulativeDistribution(T x) 
        => T.CreateSaturating(_functions.CumulativeDistribution(double.CreateChecked(x)));

    public override T LogCumulativeDistribution(T x) 
        => T.CreateSaturating(_functions.LogCumulativeDistribution(double.CreateChecked(x)));

    #endregion

    #region Reliability

    public T SurvivalFunction(T x) 
        => T.CreateSaturating(_functions.SurvivalFunction(double.CreateChecked(x)));

    public T LogSurvivalFunction(T x) 
        => T.CreateSaturating(_functions.LogSurvivalFunction(double.CreateChecked(x)));

    public T HazardFunction(T x)
        => T.CreateSaturating(_functions.HazardFunction(double.CreateChecked(x)));

    public T LogHazardFunction(T x)
        => T.CreateSaturating(_functions.LogHazardFunction(double.CreateChecked(x)));

    public T CumulativeHazardFunction(T x)
        => -LogSurvivalFunction(x);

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

    #region Generating Functions

    public T MomentGeneratingFunction(T t) 
        => T.CreateSaturating(_functions.MomentGeneratingFunction(double.CreateChecked(t)));

    public T LogMomentGeneratingFunction(T t) 
        => T.CreateSaturating(_functions.LogMomentGeneratingFunction(double.CreateChecked(t)));

    #endregion

    #region Equality

    public override string ToString() 
        => $"Irwin-Hall Distribution [N = {N}]";

    public override bool Equals(object? obj) 
        => obj is IrwinHallDistribution<T> other && N == other.N;

    public override int GetHashCode()
        => HashCode.Combine(typeof(IrwinHallDistribution<T>), N);

    #endregion
}