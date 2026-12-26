using System.Numerics;
using MathForge.Core.Attributes;
using MathForge.Characteristics.Quantiles;
using MathForge.Characteristics.Support;
using MathForge.Intervals;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Entropy;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Beta;

/// <summary>
/// Represents the beta-PERT distribution on a bounded interval with a specified mode.
/// </summary>
/// <typeparam name="T">The floating-point numeric type.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
public sealed class PertDistribution<T> : ContinuousDistribution<T>,
    IQuartiles<T>, 
    IIntervalSupport<T>,
    IUnivariateMoments<T>,
    IMode<T>, 
    IDifferentialEntropy<T>,
    IHazardFunction<T>
    where T : IFloatingPointIeee754<T>
{
    private readonly BetaDistribution<T> _beta;
    private readonly T _width;
    private readonly T _logWidth;

    /// <summary>
    /// Creates a symmetric beta-PERT distribution on [0, 1].
    /// </summary>
    public PertDistribution() : this(T.Zero, Fractions<T>.Half, T.One) { }

    /// <summary>
    /// Creates the distribution with the conventional concentration of four.
    /// </summary>
    public PertDistribution(T minimum, T mode, T maximum) : this(minimum, mode, maximum, Numbers<T>.Four) { }

    /// <summary>
    /// Creates the beta-PERT distribution; the conventional concentration is four.
    /// </summary>
    public PertDistribution(T minimum, T mode, T maximum, T concentration)
    {
        MathGuard.ThrowIfNotFinite(minimum);
        MathGuard.ThrowIfNotFinite(mode);
        MathGuard.ThrowIfNotFinite(maximum);
        MathGuard.ThrowIfLessThanOrEqual(maximum, minimum);
        MathGuard.ThrowIfLessThan(mode, minimum);
        MathGuard.ThrowIfGreaterThan(mode, maximum);
        MathGuard.ThrowIfNotPositiveFinite(concentration);
        
        _width = maximum - minimum;
       
        MathGuard.ThrowIfNotFinite(_width, paramName: nameof(maximum));
        
        _logWidth = T.Log(_width);
        
        Minimum = minimum;
        Maximum = maximum;
        Mode = mode;
        Concentration = concentration;
        
        _beta = new BetaDistribution<T>(T.One + concentration * ((mode - minimum) / _width), T.One + concentration * ((maximum - mode) / _width));
    }

    /// <summary>Lower bound.</summary>
    public T Minimum { get; }
   
    /// <summary>Upper bound.</summary>
    public T Maximum { get; }
    
    /// <summary>Specified mode.</summary>
    public T Mode { get; }
   
    /// <summary>Concentration controlling the influence of the mode.</summary>
    public T Concentration { get; }
    
    /// <summary>Expected value.</summary>
    public T Mean => T.FusedMultiplyAdd(_width, _beta.Mean, Minimum);

    /// <summary>Gets the first quartile.</summary>
    public T FirstQuartile => Quantile(Fractions<T>.Quarter);

    /// <summary>Gets the third quartile.</summary>
    public T ThirdQuartile => Quantile(Fractions<T>.ThreeQuarters);

    /// <summary>Gets the interquartile range.</summary>
    public T InterquartileRange => ThirdQuartile - FirstQuartile;

    /// <summary>Gets the support interval.</summary>
    public Interval<T> Support => Interval.Closed(Minimum, Maximum);

    /// <summary>Indicates that the support has finite boundaries.</summary>
    public bool IsBounded => true;

    /// <summary>Gets the variance.</summary>
    public T Variance => _beta.Variance * _width * _width;

    /// <summary>Gets the third standardized moment.</summary>
    public T Skewness => _beta.Skewness;

    /// <summary>Gets the excess kurtosis.</summary>
    public T ExcessKurtosis => _beta.ExcessKurtosis;

    /// <summary>Gets the kurtosis.</summary>
    public T Kurtosis => ExcessKurtosis + Numbers<T>.Three;

    /// <summary>Gets the univariate moment characteristics.</summary>
    public UnivariateMoments<T> Moments => new(Mean, Variance, Skewness, ExcessKurtosis);

    /// <summary>Gets the differential entropy.</summary>
    public T DifferentialEntropy => _beta.DifferentialEntropy + _logWidth;

    /// <summary>Gets the standard deviation.</summary>
    public T StandardDeviation => _width * _beta.StandardDeviation;

    /// <summary>Gets the mode set.</summary>
    public IModalSet<T> ModalSet => new SingletonModalSet<T>(Mode);

    /// <summary>
    /// Determines whether an outcome is within the support.
    /// </summary>
    public bool Contains(T x)
        => Support.Contains(x);
    
    /// <inheritdoc />
    public override T LogProbabilityDensity(T x) 
        => _beta.LogProbabilityDensity((x - Minimum) / _width) - _logWidth;
   
    /// <inheritdoc />
    public override T ProbabilityDensity(T x) 
        => T.Exp(LogProbabilityDensity(x));
    
    /// <inheritdoc />
    public override T CumulativeDistribution(T x)
        => _beta.CumulativeDistribution((x - Minimum) / _width);
   
    /// <inheritdoc />
    public override T Quantile(T p) 
        => p == T.One ? Maximum : T.FusedMultiplyAdd(_width, _beta.Quantile(p), Minimum);
   
    /// <inheritdoc />
    public override T Sample(IRandom random)
        => T.FusedMultiplyAdd(_width, _beta.Sample(random), Minimum);
    
    /// <inheritdoc />
    public T LogSurvivalFunction(T x) 
        => x <= Minimum ? T.Zero : x >= Maximum ? T.NegativeInfinity : _beta.LogSurvivalFunction((x - Minimum) / _width);
    
    /// <inheritdoc />
    public T SurvivalFunction(T x) 
        => T.Exp(LogSurvivalFunction(x));
   
    /// <inheritdoc />
    public T HazardFunction(T x)
        => T.Exp(LogHazardFunction(x));
    
    /// <inheritdoc />
    public T LogHazardFunction(T x)
        => x >= Maximum ? T.NaN : LogProbabilityDensity(x) - LogSurvivalFunction(x);
    
    /// <inheritdoc />
    public T CumulativeHazardFunction(T x)
        => -LogSurvivalFunction(x);
    
    /// <inheritdoc />
    public override T LogCumulativeDistribution(T x)
        => _beta.LogCumulativeDistribution((x - Minimum) / _width);
}
