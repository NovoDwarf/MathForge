using System.Numerics;
using MathForge.Characteristics.Quantiles;
using MathForge.Characteristics.Support;
using MathForge.Intervals;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Entropy;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Core.Attributes;
using MathForge.Numerics.Constants;

namespace MathForge.Distributions.Univariate.Continuous.Gamma;

/// <summary>
/// Represents the chi-squared distribution with positive degrees of freedom.
/// </summary>
/// <typeparam name="T">The floating-point numeric type.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Semibounded")]
[UsedImplicitly]
public sealed class ChiSquaredDistribution<T> : ContinuousDistribution<T>,
    IQuartiles<T>, 
    IUnivariateMoments<T>,
    IRawMoments<T>,
    ICentralMoments<T>, 
    IStandardizedMoments<T>, 
    IMode<T>,
    IDifferentialEntropy<T>,
    IHazardFunction<T>, 
    IIntervalSupport<T>
    where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
{
    private readonly GammaDistribution<T> _gamma;

    /// <summary>
    /// Creates the chi-squared distribution with one degree of freedom.
    /// </summary>
    public ChiSquaredDistribution() : this(T.One) { }

    /// <summary>
    /// Creates the distribution with the specified positive degrees of freedom.
    /// </summary>
    public ChiSquaredDistribution(T degreesOfFreedom)
    {
        MathGuard.ThrowIfNotPositiveFinite(degreesOfFreedom);
       
        DegreesOfFreedom = degreesOfFreedom;
       
        _gamma = new GammaDistribution<T>(degreesOfFreedom / Numbers<T>.Two, Numbers<T>.Two);
    }

    /// <summary>Degrees of freedom.</summary>
    public T DegreesOfFreedom { get; }
    
    /// <summary>Expected value.</summary>
    public T Mean => DegreesOfFreedom;
    
    /// <summary>Variance.</summary>
    public T Variance => Numbers<T>.Two * DegreesOfFreedom;
  
    /// <summary>Gets the first quartile.</summary>
    public T FirstQuartile => Quantile(Fractions<T>.Quarter);

    /// <summary>Gets the third quartile.</summary>
    public T ThirdQuartile => Quantile(Fractions<T>.ThreeQuarters);

    /// <summary>Gets the interquartile range.</summary>
    public T InterquartileRange => ThirdQuartile - FirstQuartile;

    /// <summary>Gets the lower boundary of the support.</summary>
    public T Minimum => T.Zero;

    /// <summary>Gets the upper boundary of the support.</summary>
    public T Maximum => T.PositiveInfinity;

    /// <summary>Gets the support interval.</summary>
    public Interval<T> Support => Interval.ClosedOpen(Minimum, Maximum);

    /// <summary>Gets the third standardized moment.</summary>
    public T Skewness => _gamma.Skewness;

    /// <summary>Gets the excess kurtosis.</summary>
    public T ExcessKurtosis => _gamma.ExcessKurtosis;

    /// <summary>Gets the kurtosis.</summary>
    public T Kurtosis => ExcessKurtosis + Numbers<T>.Three;

    /// <summary>Gets the univariate moment characteristics.</summary>
    public UnivariateMoments<T> Moments => new(Mean, Variance, Skewness, ExcessKurtosis);

    /// <summary>Gets the mode.</summary>
    public T Mode => _gamma.Mode;

    /// <summary>Gets the set of modes.</summary>
    public IModalSet<T> ModalSet => new SingletonModalSet<T>(Mode);

    /// <summary>Gets the differential entropy.</summary>
    public T DifferentialEntropy => _gamma.DifferentialEntropy;

    /// <summary>Gets the standard deviation.</summary>
    public T StandardDeviation => T.Sqrt(DegreesOfFreedom) * T.Sqrt(Numbers<T>.Two);

    /// <inheritdoc />
    public bool Contains(T x) => T.IsFinite(x) && x >= T.Zero;
    
    /// <inheritdoc />
    public override T ProbabilityDensity(T x)
        => _gamma.ProbabilityDensity(x);
   
    /// <inheritdoc />
    public override T LogProbabilityDensity(T x)
        => _gamma.LogProbabilityDensity(x);
    
    /// <inheritdoc />
    public override T CumulativeDistribution(T x)
        => _gamma.CumulativeDistribution(x);

    /// <inheritdoc />
    public override T LogCumulativeDistribution(T x)
        => _gamma.LogCumulativeDistribution(x);
    
    /// <inheritdoc />
    public override T Quantile(T p)
        => _gamma.Quantile(p);
   
    /// <inheritdoc />
    public override T Sample(IRandom random)
        => _gamma.Sample(random);
    
    /// <inheritdoc />
    public T RawMoment(int order)
        => _gamma.RawMoment(order);
    
    /// <inheritdoc />
    public T CentralMoment(int order) 
        => _gamma.CentralMoment(order);
    
    /// <inheritdoc />
    public T StandardizedMoment(int order) 
        => _gamma.StandardizedMoment(order);

    /// <inheritdoc />
    public T LogSurvivalFunction(T x) 
        => _gamma.LogSurvivalFunction(x);
    
    /// <inheritdoc />
    public T SurvivalFunction(T x) 
        => _gamma.SurvivalFunction(x);
   
    /// <inheritdoc />
    public T HazardFunction(T x) 
        => _gamma.HazardFunction(x);
   
    /// <inheritdoc />
    public T LogHazardFunction(T x)
        => _gamma.LogHazardFunction(x);
    
    /// <inheritdoc />
    public T CumulativeHazardFunction(T x) 
        => -LogSurvivalFunction(x);
}
