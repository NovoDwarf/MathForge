using System.Numerics;
using MathForge.Characteristics.Support;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Core.Attributes;
using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.Distributions.Univariate.Discrete.Poisson;
using MathForge.Numerical.SpecialFunctions.Beta;
using MathForge.Numerics.Constants;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

/// <summary>
/// Represents the beta-negative binomial number of failures before a positive target success count, with a beta-distributed success probability.
/// </summary>
[Categories("Distributions", "Univariate", "Discrete", "Infinite")]
public class BinomialBetaNegativeDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>, ILowerBoundedSupport<TInteger>, ISupport<TInteger>, IFactorialMoments<TReal>, IMultipleModes<TInteger>
    where TInteger : IBinaryInteger<TInteger>
    where TReal : IFloatingPointIeee754<TReal>
{
    private readonly TReal _logInitialMass;

    /// <summary>
    /// Creates a beta-negative binomial law with one success and a uniform success probability.
    /// </summary>
    public BinomialBetaNegativeDistribution() : this(TReal.One, TReal.One, TReal.One) { }

    /// <summary>
    /// Creates the law with a positive success-count shape and beta shape parameters.
    /// </summary>
    public BinomialBetaNegativeDistribution(TReal shape, TReal alpha, TReal beta)
    {
        MathGuard.ThrowIfNotPositiveFinite(shape);
        MathGuard.ThrowIfNotPositiveFinite(alpha);
        MathGuard.ThrowIfNotPositiveFinite(beta);
       
        Shape = shape;
        Alpha = alpha;
        Beta = beta;
       
        _logInitialMass = LogBetaRatioFunction.Calculate(alpha, beta, shape);
    }

    /// <summary>Target success count or positive real shape.</summary>
    public TReal Shape { get; }
    
    /// <summary>First beta shape.</summary>
    public TReal Alpha { get; }
   
    /// <summary>Second beta shape.</summary>
    public TReal Beta { get; }
   
    /// <summary>Expected number of failures, infinite when the first beta shape is at most one.</summary>
    public TReal Mean => Alpha <= TReal.One ? TReal.PositiveInfinity : Shape * (Beta / (Alpha - TReal.One));

    /// <summary>Lower bound of the support.</summary>
    public TInteger Minimum => TInteger.Zero;
    
    /// <summary>Variance is undefined when the mean is infinite, and infinite when the mean exists but the second moment diverges.</summary>
    public TReal Variance 
        => Alpha <= TReal.One ? TReal.NaN : Alpha <= Numbers<TReal>.Two ? TReal.PositiveInfinity : Mean * ((Alpha + Beta - TReal.One) / (Alpha - TReal.One)) * ((Alpha + Shape - TReal.One) / (Alpha - Numbers<TReal>.Two));
    
    /// <inheritdoc />
    public IReadOnlyList<TInteger> Modes
    {
        get
        {
            var location = (Shape - TReal.One) / (Alpha + TReal.One) * (Beta - TReal.One);
           
            if (location < TReal.One) 
                return Array.AsReadOnly([Minimum]);
            
            var mode = TInteger.CreateChecked(TReal.Floor(location));
           
            return TReal.IsInteger(location) ? Array.AsReadOnly([mode - TInteger.One, mode]) : Array.AsReadOnly([mode]);
        }
    }

    /// <summary>The standard deviation.</summary>
    public TReal StandardDeviation => TReal.Sqrt(Variance);
    
    /// <inheritdoc />
    public bool Contains(TInteger value) 
        => value >= Minimum;
    
    /// <inheritdoc />
    public override TInteger Sample(IRandom random)
    {
        // Use the latent beta odds in logarithmic coordinates to avoid rounding p to zero or one.
        var logSuccess = GammaSampler<TReal>.SampleLog(random, Alpha);
        var logFailure = GammaSampler<TReal>.SampleLog(random, Beta);
        var logRate = GammaSampler<TReal>.SampleLog(random, Shape) + logFailure - logSuccess;
       
        return PoissonSampler<TReal>.Sample<TInteger>(random, TReal.Exp(logRate));
    }
    
    /// <summary>Returns the falling factorial moment, infinite if the requested moment does not exist.</summary>
    public TReal FactorialMoment(int order)
    {
        MathGuard.ThrowIfNegative(order);
        
        if (order == 0)
            return TReal.One;
        
        if (Alpha <= TReal.CreateChecked(order)) 
            return TReal.PositiveInfinity;
       
        var result = TReal.One;
      
        for (var index = 0; index < order; index++)
        {
            var n = TReal.CreateChecked(index);
            result *= (Shape + n) * ((Beta + n) / (Alpha - n - TReal.One));
        }
        
        return result;
    }

    /// <inheritdoc />
    public override TReal LogProbabilityMass(TInteger x)
    {
        if (x < Minimum)
            return TReal.NegativeInfinity;
       
        if (x == Minimum) 
            return _logInitialMass;
       
        var value = TReal.CreateChecked(x);
        var logCoefficient = -TReal.Log(value) - LogBetaFunction.Calculate(value, Shape);
       
        return TReal.Min(TReal.Zero, _logInitialMass + logCoefficient + LogBetaRatioFunction.Calculate(Beta, Alpha + Shape, value));
    }

    /// <inheritdoc />
    public override TReal ProbabilityMass(TInteger x)
        => TReal.Exp(LogProbabilityMass(x));
   
    /// <summary>Returns logarithmic cumulative probability; bounded to one million terms.</summary>
    public override TReal LogCumulativeDistribution(TInteger x)
        => DiscreteMassSeries<TInteger, TReal>.LogCumulative(LogProbabilityMass, Minimum, x);
   
    /// <inheritdoc />
    public override TReal CumulativeDistribution(TInteger x)
        => TReal.Exp(LogCumulativeDistribution(x));
   
    /// <summary>Returns the quantile using a bounded direct summation (one million terms).</summary>
    public override TInteger Quantile(TReal p) 
        => DiscreteMassSeries<TInteger, TReal>.Quantile(LogProbabilityMass, Minimum, p);
}