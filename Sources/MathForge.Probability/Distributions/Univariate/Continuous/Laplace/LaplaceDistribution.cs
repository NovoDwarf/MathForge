using System.Numerics;
using MathForge.Core.Attributes;
using MathForge.Characteristics.Quantiles;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Entropy;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling;
namespace MathForge.Distributions.Univariate.Continuous.Laplace;

/// <summary>
/// Represents the Laplace distribution with location and positive scale.
/// </summary>
/// <typeparam name="T">The floating-point numeric type.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Unbounded")]
public sealed class LaplaceDistribution<T> : ContinuousDistribution<T>, 
    IQuartiles<T>, 
    IUnivariateMoments<T>,
    IMode<T>, 
    IHazardFunction<T>,
    IDifferentialEntropy<T>, 
    ICentralMoments<T>,
    IStandardizedMoments<T>
    where T : IFloatingPointIeee754<T>
{
    /// <summary>
    /// Creates the standard Laplace distribution.
    /// </summary>
    public LaplaceDistribution() : this(T.Zero, T.One) { }

    /// <summary>
    /// Creates a Laplace distribution.
    /// </summary>
    public LaplaceDistribution(T location, T scale)
    {
        MathGuard.ThrowIfNotFinite(location);
        MathGuard.ThrowIfNotPositiveFinite(scale);
      
        Location = location;
        Scale = scale;
    }

    /// <summary>Location parameter.</summary>
    public T Location { get; }
   
    /// <summary>Positive scale parameter.</summary>
    public T Scale { get; }
    
    /// <summary>Expected value.</summary>
    public T Mean => Location;
   
    /// <inheritdoc />
    public override T Median => Location;
    
    /// <summary>Variance of the distribution.</summary>
    public T Variance => StandardDeviation * StandardDeviation;

    /// <summary>Gets the first quartile.</summary>
    public T FirstQuartile => Quantile(T.CreateChecked(0.25));

    /// <summary>Gets the third quartile.</summary>
    public T ThirdQuartile => Quantile(T.CreateChecked(0.75));

    /// <summary>Gets the interquartile range.</summary>
    public T InterquartileRange => ThirdQuartile - FirstQuartile;

    /// <summary>Gets the lower boundary of the support.</summary>
    public T Minimum => T.NegativeInfinity;

    /// <summary>Gets the upper boundary of the support.</summary>
    public T Maximum => T.PositiveInfinity;

    /// <summary>Gets the third standardized moment.</summary>
    public T Skewness => T.Zero;

    /// <summary>Gets the excess kurtosis.</summary>
    public T ExcessKurtosis => T.CreateChecked(3);

    /// <summary>Gets the kurtosis.</summary>
    public T Kurtosis => ExcessKurtosis + T.CreateChecked(3);

    /// <summary>Gets the univariate moment characteristics.</summary>
    public UnivariateMoments<T> Moments => new(Mean, Variance, Skewness, ExcessKurtosis);

    /// <summary>Gets the mode.</summary>
    public T Mode => Location;

    /// <summary>Gets the set of modes.</summary>
    public IModalSet<T> ModalSet => new SingletonModalSet<T>(Mode);

    /// <summary>Gets the differential entropy.</summary>
    public T DifferentialEntropy => T.One + T.Log(T.CreateChecked(2)) + T.Log(Scale);

    /// <summary>Indicates that the density is symmetric.</summary>
    public bool IsSymmetric => true;

    /// <summary>Gets the standard deviation.</summary>
    public T StandardDeviation => T.Sqrt(T.CreateChecked(2)) * Scale;

    /// <summary>Determines whether an outcome is within the support.</summary>
    public bool Contains(T x) => T.IsFinite(x);
    
    /// <inheritdoc />
    public override T LogProbabilityDensity(T x) 
        => -T.Abs(Standardize(x)) - T.Log(Scale) - T.Log(T.CreateChecked(2));
    
    /// <inheritdoc />
    public override T ProbabilityDensity(T x) 
        => T.Exp(LogProbabilityDensity(x));
    
    /// <inheritdoc />
    public override T CumulativeDistribution(T x)
    {
        var z = Standardize(x);
        return z <= T.Zero ? T.CreateChecked(0.5) * T.Exp(z) : T.One - T.CreateChecked(0.5) * T.Exp(-z);
    }

    /// <inheritdoc />
    public override T LogCumulativeDistribution(T x)
    {
        var z = Standardize(x);
        return z <= T.Zero ? z - T.Log(T.CreateChecked(2)) : T.LogP1(-T.CreateChecked(0.5) * T.Exp(-z));
    }

    /// <inheritdoc />
    public override T Quantile(T p)
    {
        ValidateProbability(p);
       
        var z = p <= T.CreateChecked(0.5) ? T.Log(p) + T.Log(T.CreateChecked(2)) : -T.LogP1(-p) - T.Log(T.CreateChecked(2));
        return T.FusedMultiplyAdd(Scale, z, Location);
    }

    /// <inheritdoc />
    public override T Sample(IRandom random)
        => Quantile(UniformSampler.NextOpenUnit<T>(random));
    
    /// <inheritdoc />
    public T CentralMoment(int order)
    {
        MathGuard.ThrowIfNegative(order);
       
        if ((order & 1) != 0) 
            return T.Zero;
       
        var moment = T.One;
       
        for (var index = 1; index <= order; index++)
        {
            moment *= Scale * T.CreateChecked(index);
           
            if (T.IsPositiveInfinity(moment)) 
                return moment;
        }
        
        return moment;
    }

    /// <inheritdoc />
    public T StandardizedMoment(int order)
    {
        MathGuard.ThrowIfNegative(order);
       
        if ((order & 1) != 0) 
            return T.Zero;
        
        var moment = T.One;
      
        for (var index = 1; index <= order; index++)
        {
            moment *= T.CreateChecked(index) / T.Sqrt(T.CreateChecked(2));
            if (T.IsPositiveInfinity(moment)) return moment;
        }
        
        return moment;
    }

    /// <inheritdoc />
    public T LogSurvivalFunction(T x)
    {
        var z = Standardize(x);
        return z >= T.Zero ? -z - T.Log(T.CreateChecked(2)) : T.LogP1(-T.CreateChecked(0.5) * T.Exp(z));
    }
   
    /// <inheritdoc />
    public T SurvivalFunction(T x)
        => T.Exp(LogSurvivalFunction(x));
   
    /// <inheritdoc />
    public T LogHazardFunction(T x) 
        => x >= Location ? -T.Log(Scale) : LogProbabilityDensity(x) - LogSurvivalFunction(x);
   
    /// <inheritdoc />
    public T HazardFunction(T x) 
        => T.Exp(LogHazardFunction(x));
    
    /// <inheritdoc />
    public T CumulativeHazardFunction(T x) 
        => -LogSurvivalFunction(x);
    
    private T Standardize(T x)
    {
        var difference = x - Location;
        return T.IsInfinity(difference) && T.IsFinite(x)
            ? x / Scale - Location / Scale
            : difference / Scale;
    }
}
