using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Functions.Beta;
using MathForge.Intervals;
using MathForge.Numerical.Functions.Specials.Beta;
using MathForge.Numerical.Functions.Specials.Gamma;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Continuous;

namespace MathForge.Distributions.Univariate.Continuous;


[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
public sealed partial class BetaDistribution<T>
    : ContinuousDistribution<T>,
      IUnivariateMoments<T>,
      IRawMoments<T>,
      ICentralMoments<T>,
      IStandardizedMoments<T>,
      IIntervalSupport<T>,
      IModalDistribution<T>,
      IHazardFunction<T>,
      IDifferentialEntropy<T>
    where T : IFloatingPointIeee754<T>
{
    private static readonly T Half = Numbers<T>.Half;
    private static readonly Interval<T> SupportInterval = Interval.Closed(T.Zero, T.One);

    private readonly BetaFunctions _functions;
    private readonly UnivariateMoments<T> _moments;

    public BetaDistribution() : this(T.One, T.One) { }

    public BetaDistribution(T alpha, T beta)
    {
        MathArgumentException.ThrowIfNotFinite(alpha);
        MathArgumentException.ThrowIfNegativeOrZero(alpha);

        MathArgumentException.ThrowIfNotFinite(beta);
        MathArgumentException.ThrowIfNegativeOrZero(beta);

        Alpha = alpha;
        Beta = beta;

        _functions = new BetaFunctions(double.CreateChecked(alpha), double.CreateChecked(beta));
        _moments = _functions.Moments.ConvertTo<T>();

        ModalSet = CalculateModalSet();
    }

    public T Alpha { get; }

    public T Beta { get; }

    public bool IsUniform => Alpha == T.One && Beta == T.One;

    public bool IsSymmetric => Alpha == Beta;

    public bool IsArcsin => Alpha == Half && Beta == Half;

    #region Characteristics

    public T Minimum => T.Zero;

    public T Maximum => T.One;

    public T Mean => _moments.Mean;

    public override T Median => IsSymmetric ? Half : base.Median;

    public T Variance => _moments.Variance;

    public T StandardDeviation => T.CreateSaturating(_functions.StandardDeviation);

    public T Skewness => _moments.Skewness;

    public T ExcessKurtosis => _moments.ExcessKurtosis;

    public T Kurtosis => _moments.Kurtosis;

    public T DifferentialEntropy => T.CreateSaturating(_functions.DifferentialEntropy);

    public UnivariateMoments<T> Moments => _moments;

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

        return BetaSampler.Sample(random, Alpha, Beta);
    }

    #endregion

    #region Probability Functions

    public override T Quantile(T p)
    {
        ValidateProbability(p);

        if (p == T.Zero || p == T.One || IsUniform)
            return p;

        if (IsSymmetric && p == Half)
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

    #endregion

    #region Modality

    private IModalSet<T> CalculateModalSet()
    {
        if (IsUniform)
            return new IntervalModalSet<T>(Support);

        if (Alpha < T.One && Beta < T.One)
            return new FiniteModalSet<T>([T.Zero, T.One]);

        if (Alpha <= T.One && Beta >= T.One)
            return new SingletonModalSet<T>(T.Zero);

        if (Beta <= T.One && Alpha >= T.One)
            return new SingletonModalSet<T>(T.One);

        var mode = T.CreateSaturating(_functions.InteriorMode);

        return new SingletonModalSet<T>(mode);
    }

    #endregion

    #region Equality

    public override string ToString()
    {
        return $"Beta Distribution [Alpha = {Alpha}, Beta = {Beta}]";
    }

    public override bool Equals(object? obj)
    {
        return obj is BetaDistribution<T> other && Alpha.Equals(other.Alpha) && Beta.Equals(other.Beta);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(typeof(BetaDistribution<T>), Alpha, Beta);
    }

    #endregion
}