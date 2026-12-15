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
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Continuous;

namespace MathForge.Distributions.Univariate.Continuous.Beta;

[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
[UsedImplicitly]
public sealed class GeneralizedBetaFirstKindDistribution<T> : ContinuousDistribution<T>,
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
    private static readonly T Two = Numbers<T>.Two;

    private readonly GeneralizedBetaFirstKindFunctions<T> _functions;

    public GeneralizedBetaFirstKindDistribution() : this(Two, Two, T.One, T.One) { }

    public GeneralizedBetaFirstKindDistribution(T alpha, T beta, T p, T scale)
    {
        MathArgumentException.ThrowIfNotFinite(alpha);
        MathArgumentException.ThrowIfNegativeOrZero(alpha);

        MathArgumentException.ThrowIfNotFinite(beta);
        MathArgumentException.ThrowIfNegativeOrZero(beta);

        MathArgumentException.ThrowIfNotFinite(p);
        MathArgumentException.ThrowIfNegativeOrZero(p);

        MathArgumentException.ThrowIfNotFinite(scale);
        MathArgumentException.ThrowIfNegativeOrZero(scale);

        Alpha = alpha;
        Beta = beta;
        P = p;
        Scale = scale;

        _functions = new GeneralizedBetaFirstKindFunctions<T>(alpha, beta, p, scale);
        Moments = _functions.Moments.ConvertTo<T>();

        Support = Interval.Closed(T.Zero, Scale);
        ModalSet = CalculateModalSet();
    }

    public T Alpha { get; }

    public T Beta { get; }

    public T P { get; }

    public T Scale { get; }

    public bool IsBeta => P == T.One && Scale == T.One;

    public bool IsScaledBeta => P == T.One;

    public bool IsUniform => _functions.IsUniform;

    public bool IsSymmetric => _functions.IsSymmetric;

    #region Characteristics

    public T Minimum => T.Zero;

    public T Maximum => Scale;

    public T Mean => Moments.Mean;

    public override T Median => T.CreateSaturating(_functions.Median);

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
        return IsUniform ? Scale * random.NextFloatingPoint<T>() : GeneralizedBetaFirstKindSampler.Sample(random, Alpha, Beta, P, Scale);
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
            return Scale * p;

        return T.CreateSaturating(_functions.Quantile(p));
    }

    public override T ProbabilityDensity(T x) 
        => T.CreateSaturating(_functions.ProbabilityDensity(x));

    public override T LogProbabilityDensity(T x)
        => T.CreateSaturating(_functions.LogProbabilityDensity(x));

    public override T CumulativeDistribution(T x) 
        => T.CreateSaturating(_functions.CumulativeDistribution(x));

    public override T LogCumulativeDistribution(T x) 
        => T.CreateSaturating(_functions.LogCumulativeDistribution(x));

    #endregion

    #region Reliability

    public T SurvivalFunction(T x) 
        => T.CreateSaturating(_functions.SurvivalFunction(x));

    public T LogSurvivalFunction(T x) 
        => T.CreateSaturating(_functions.LogSurvivalFunction(x));

    public T HazardFunction(T x) 
        => T.CreateSaturating(_functions.HazardFunction(x));

    public T LogHazardFunction(T x) 
        => T.CreateSaturating(_functions.LogHazardFunction(x));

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

    #endregion

    #region Modality

    private IModalSet<T> CalculateModalSet()
    {
        if (IsUniform)
            return new IntervalModalSet<T>(Support);
        
        return _functions.AlphaP switch
        {
            < 1.0 when Beta < T.One => new FiniteModalSet<T>([Minimum, Maximum]),
            <= 1.0 when Beta >= T.One => new SingletonModalSet<T>(Minimum),
            >= 1.0 when Beta <= T.One => new SingletonModalSet<T>(Maximum),
            _ => new SingletonModalSet<T>(T.CreateSaturating(_functions.InteriorMode))
        };
    }

    #endregion

    #region Equality

    public override string ToString() 
        => $"Generalized Beta First Kind Distribution [Alpha = {Alpha}, Beta = {Beta}, P = {P}, Scale = {Scale}]";

    public override bool Equals(object? obj) 
        => obj is GeneralizedBetaFirstKindDistribution<T> other
           && Alpha.Equals(other.Alpha)
           && Beta.Equals(other.Beta)
           && P.Equals(other.P)
           && Scale.Equals(other.Scale);

    public override int GetHashCode() 
        => HashCode.Combine(typeof(GeneralizedBetaFirstKindDistribution<T>), Alpha, Beta, P, Scale);

    #endregion
}