using System.Numerics;
using MathForge.Abstractions;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Distributions.Univariate.Continuous.Normal;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Mixed;

/// <summary>
/// Distribution of max(0, X) for a normally distributed variable X.
/// </summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Univariate", "Mixed")]
public sealed class RectifiedGaussianDistribution<T> : IMixedDistribution<T>, 
    ISupport<T>, 
    ISurvivalFunction<T>
    where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
{
    private readonly NormalDistribution<T> _normal;

    /// <summary>
    /// Creates a rectified standard normal distribution.
    /// </summary>
    public RectifiedGaussianDistribution() : this(T.Zero, T.One) { }

    /// <summary>
    /// Creates a rectified normal distribution with the specified underlying mean and standard deviation.
    /// </summary>
    public RectifiedGaussianDistribution(T mean, T standardDeviation)
    {
        _normal = new NormalDistribution<T>(mean, standardDeviation);
    }

    /// <summary>Gets the expectation, using the positive truncated component.</summary>
    public T Mean
    {
        get
        {
            var logPositive = _normal.LogSurvivalFunction(T.Zero);
            if (T.IsNegativeInfinity(logPositive)) return T.Zero;
            if (T.IsZero(logPositive)) return Location;
            var positive = new TruncatedNormalFunctions<T>(Location, Scale, T.Zero, T.PositiveInfinity);
            return T.Exp(logPositive + T.Log(positive.Mean));
        }
    }

    /// <summary>Gets the variance, including the contribution from the atom at zero.</summary>
    public T Variance
    {
        get
        {
            var logPositive = _normal.LogSurvivalFunction(T.Zero);
            
            if (T.IsNegativeInfinity(logPositive)) 
                return T.Zero;
           
            if (T.IsZero(logPositive)) 
                return _normal.Variance;
           
            var positive = new TruncatedNormalFunctions<T>(Location, Scale, T.Zero, T.PositiveInfinity);
            var two = T.One + T.One;
            var within = T.Exp(logPositive / two + T.Log(positive.StandardDeviation));
            var between = T.Exp((logPositive + LogAtomProbability) / two + T.Log(positive.Mean));
           
            return T.FusedMultiplyAdd(within, within, between * between);
        }
    }

    /// <summary>Gets the standard deviation of the rectified variable.</summary>
    public T StandardDeviation => T.Sqrt(Variance);

    /// <summary>Gets the underlying normal location.</summary>
    public T Location => _normal.Mean;

    /// <summary>Gets the underlying normal standard deviation.</summary>
    public T Scale => _normal.StandardDeviation;

    /// <summary>Gets the probability mass at zero.</summary>
    public T AtomProbability => _normal.CumulativeDistribution(T.Zero);

    /// <summary>Gets the logarithmic probability mass at zero.</summary>
    public T LogAtomProbability => _normal.LogCumulativeDistribution(T.Zero);
    
    /// <summary>Gets the median of the rectified variable.</summary>
    public T Median => Quantile(T.One / (T.One + T.One));
    
    /// <inheritdoc />
    public T Sample(IRandom random) => T.Max(T.Zero, _normal.Sample(random));
    
    /// <summary>
    /// Checks membership in the nonnegative, finite support.
    /// </summary>
    public bool Contains(T value) 
        => T.IsFinite(value) && value >= T.Zero;

    /// <summary>
    /// Evaluates the logarithmic density of the continuous component.
    /// </summary>
    public T LogContinuousDensity(T x)
        => T.IsNaN(x) ? T.NaN : x > T.Zero ? _normal.LogProbabilityDensity(x) : T.NegativeInfinity;

    /// <summary>
    /// Evaluates the logarithmic point mass of the discrete component.
    /// </summary>
    public T LogProbabilityMass(T x)
        => T.IsNaN(x) ? T.NaN : T.IsZero(x) ? LogAtomProbability : T.NegativeInfinity;

    /// <inheritdoc />
    public T SurvivalFunction(T x) 
        => x < T.Zero ? T.One : _normal.SurvivalFunction(x);

    /// <inheritdoc />
    public T LogSurvivalFunction(T x)
        => x < T.Zero ? T.Zero : _normal.LogSurvivalFunction(x);

    /// <inheritdoc />
    public T ContinuousDensity(T x) 
        => T.IsNaN(x) ? T.NaN : x > T.Zero ? _normal.ProbabilityDensity(x) : T.Zero;

    /// <inheritdoc />
    public T ProbabilityMass(T x)
        => T.IsNaN(x) ? T.NaN : T.IsZero(x) ? _normal.CumulativeDistribution(T.Zero) : T.Zero;

    /// <inheritdoc />
    public T CumulativeDistribution(T x)
        => x < T.Zero ? T.Zero : _normal.CumulativeDistribution(x);

    /// <inheritdoc />
    public T LogCumulativeDistribution(T x)
        => x < T.Zero ? T.NegativeInfinity : _normal.LogCumulativeDistribution(x);

    /// <inheritdoc />
    public T Quantile(T p)
    {
        MathGuard.ThrowIfNotProbability(p);
        return T.Max(T.Zero, _normal.Quantile(p));
    }
}
