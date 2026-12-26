using System.Numerics;
using MathForge.Numerics.Logarithmic;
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

namespace MathForge.Distributions.Univariate.Continuous.Normal;

/// <summary>
/// Represents the logistic transformation of a normal variable.
/// </summary>
/// <typeparam name="T">The floating-point numeric type.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
public class LogitNormalDistribution<T> : ContinuousDistribution<T>, 
    IQuartiles<T>,
    IIntervalSupport<T>,
    IHazardFunction<T>
    where T : IFloatingPointIeee754<T>
{
    private readonly NormalDistribution<T> _normal;

    /// <summary>
    /// Creates the logit-normal law from a standard normal variable.
    /// </summary>
    public LogitNormalDistribution() : this(T.Zero, T.One) { }

    /// <summary>
    /// Creates the distribution from the specified normal parameters.
    /// </summary>
    public LogitNormalDistribution(T location, T standardDeviation)
    {
        _normal = new NormalDistribution<T>(location, standardDeviation);
    }

    /// <summary>Location of the latent normal variable.</summary>
    public T Location => _normal.Mean;
    
    /// <summary>Standard deviation of the latent normal variable.</summary>
    public T StandardDeviation => _normal.StandardDeviation;
    
    /// <summary>Gets the first quartile.</summary>
    public T FirstQuartile => Quantile(Fractions<T>.Quarter);

    /// <summary>Gets the third quartile.</summary>
    public T ThirdQuartile => Quantile(Fractions<T>.ThreeQuarters);

    /// <summary>Gets the interquartile range.</summary>
    public T InterquartileRange => ThirdQuartile - FirstQuartile;

    /// <summary>Gets the lower boundary of the support.</summary>
    public T Minimum => T.Zero;

    /// <summary>Gets the upper boundary of the support.</summary>
    public T Maximum => T.One;

    /// <summary>Gets the support interval.</summary>
    public Interval<T> Support => Interval.Open(Minimum, Maximum);

    /// <summary>Indicates that the support has finite boundaries.</summary>
    public bool IsBounded => true;

    /// <summary>Indicates whether the distribution is symmetric about one half.</summary>
    public bool IsSymmetric => Location == T.Zero;

    /// <summary>
    /// Determines whether an outcome is within the support.
    /// </summary>
    public bool Contains(T x)
        => Support.Contains(x);
    
    /// <inheritdoc />
    public override T LogProbabilityDensity(T x)
    {
        if (x <= T.Zero || x >= T.One) return T.NegativeInfinity;
        return _normal.LogProbabilityDensity(Logit(x)) - T.Log(x) - LogMath.LogOneMinusExp(T.Log(x));
    }

    /// <inheritdoc />
    public override T ProbabilityDensity(T x) 
        => T.Exp(LogProbabilityDensity(x));
   
    /// <inheritdoc />
    public override T CumulativeDistribution(T x)
        => x <= T.Zero ? T.Zero : x >= T.One ? T.One : _normal.CumulativeDistribution(Logit(x));
   
    /// <inheritdoc />
    public override T LogCumulativeDistribution(T x) 
        => x <= T.Zero ? T.NegativeInfinity : x >= T.One ? T.Zero : _normal.LogCumulativeDistribution(Logit(x));
   
    /// <inheritdoc />
    public override T Quantile(T p)
    {
        ValidateProbability(p);
       
        if (p == T.Zero) 
            return T.Zero;
        if (p == T.One) 
            return T.One;
        
        return Logistic(_normal.Quantile(p));
    }
    
    /// <inheritdoc />
    public override T Sample(IRandom random) 
        => T.Clamp(Logistic(_normal.Sample(random)), T.BitIncrement(T.Zero), T.BitDecrement(T.One));
    
    /// <inheritdoc />
    public T LogSurvivalFunction(T x) 
        => x <= T.Zero ? T.Zero : x >= T.One ? T.NegativeInfinity : _normal.LogSurvivalFunction(Logit(x));
    
    /// <inheritdoc />
    public T SurvivalFunction(T x)
        => T.Exp(LogSurvivalFunction(x));
    
    /// <inheritdoc />
    public T HazardFunction(T x) 
        => T.Exp(LogHazardFunction(x));
  
    /// <inheritdoc />
    public T LogHazardFunction(T x) 
        => x >= T.One ? T.NaN : LogProbabilityDensity(x) - LogSurvivalFunction(x);
   
    /// <inheritdoc />
    public T CumulativeHazardFunction(T x)
        => -LogSurvivalFunction(x);
    
    private static T Logit(T x) 
        => T.Log(x) - LogMath.LogOneMinusExp(T.Log(x));
   
    private static T Logistic(T x)
    {
        var e = T.Exp(-T.Abs(x));
        return x >= T.Zero ? T.One - e / (T.One + e) : e / (T.One + e);
    }
}
