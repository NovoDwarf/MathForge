using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Support;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Core.Attributes;
using MathForge.Distributions.Univariate.Discrete.Binomial;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Logarithmic;
namespace MathForge.Distributions.Univariate.Discrete.Poisson;

/// <summary>
/// Represents the sum of an independent Poisson variable and a negative binomial variable.
/// </summary>
[Categories("Distributions", "Univariate", "Discrete", "Infinite")]
public class DelaporteDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>,
    ILowerBoundedSupport<TInteger>,
    ISupport<TInteger>, 
    IUnivariateMoments<TReal>, 
    IDiscreteHazardFunction<TInteger,TReal>, 
    IProbabilityGeneratingFunction<TReal>
    where TInteger : IBinaryInteger<TInteger>
    where TReal : IFloatingPointIeee754<TReal>
{
    private readonly NegativeBinomialDistribution<TInteger, TReal> _negativeBinomial;
    private readonly PoissonDistribution<TInteger, TReal> _poisson;

    /// <summary>
    /// Creates a distribution with a unit Poisson mean and geometric negative binomial component.
    /// </summary>
    public DelaporteDistribution() : this(TReal.One, TReal.One, TReal.One / Numbers<TReal>.Two) { }

    /// <summary>
    /// Creates a Delaporte distribution with Poisson mean, negative binomial shape and success probability.
    /// </summary>
    public DelaporteDistribution(TReal lambda, TReal shape, TReal probability)
    {
        _poisson = new PoissonDistribution<TInteger, TReal>(lambda);
        _negativeBinomial = new NegativeBinomialDistribution<TInteger, TReal>(shape, probability);
    }

    /// <summary>Poisson mean.</summary>
    public TReal Lambda => _poisson.Lambda;
    
    /// <summary>Negative binomial shape.</summary>
    public TReal Shape => _negativeBinomial.Shape;
   
    /// <summary>Negative binomial success probability.</summary>
    public TReal Probability => _negativeBinomial.Probability;
   
    /// <summary>Expected value.</summary>
    public TReal Mean => Lambda + _negativeBinomial.Mean;
   
    /// <summary>Variance.</summary>
    public TReal Variance => Lambda + _negativeBinomial.Variance;

    /// <summary>Whether both summands are concentrated at zero.</summary>
    public bool IsDegenerate => TReal.IsZero(Lambda) && Probability == TReal.One;
    
    /// <inheritdoc />
    public TInteger Minimum => TInteger.Zero;
    
    /// <inheritdoc />
    public TReal StandardDeviation => TReal.Sqrt(Variance);
   
    /// <inheritdoc />
    public TReal Skewness => IsDegenerate ? TReal.NaN : (Lambda + _negativeBinomial.Variance * (Numbers<TReal>.Two - Probability) / Probability) / TReal.Pow(StandardDeviation, Numbers<TReal>.Three);
   
    /// <inheritdoc />
    public TReal ExcessKurtosis => IsDegenerate ? TReal.NaN : (Lambda + _negativeBinomial.Variance * (TReal.One + Numbers<TReal>.Six * (TReal.One - Probability) / (Probability * Probability))) / (Variance * Variance);
    
    /// <inheritdoc />
    public bool Contains(TInteger value) => value >= Minimum && (!IsDegenerate || value == Minimum);
    
    /// <inheritdoc />
    public override TInteger Sample(IRandom random)
        => checked(_poisson.Sample(random) + _negativeBinomial.Sample(random));
    
    /// <inheritdoc />
    public TReal ProbabilityGeneratingFunction(TReal z)
        => _negativeBinomial.ProbabilityGeneratingFunction(z) * TReal.Exp(Lambda * (z - TReal.One));

    /// <inheritdoc />
    public TReal LogSurvivalFunction(TInteger x) 
        => x < Minimum ? TReal.Zero : TReal.IsZero(Lambda) ? _negativeBinomial.LogSurvivalFunction(x) : Probability == TReal.One ? _poisson.LogSurvivalFunction(x) : Convolve(x, cumulative: false, survival: true);
    
    /// <inheritdoc />
    public TReal SurvivalFunction(TInteger x) => TReal.Exp(LogSurvivalFunction(x));
    
    /// <inheritdoc />
    public TReal LogHazardFunction(TInteger x) 
        => !Contains(x) ? TReal.NaN : x == Minimum ? LogProbabilityMass(x) : DiscreteProbability.LogHazard(LogProbabilityMass(x), LogSurvivalFunction(x - TInteger.One));
   
    /// <inheritdoc />
    public TReal HazardFunction(TInteger x) => TReal.Exp(LogHazardFunction(x));

    /// <inheritdoc />
    public override TReal LogProbabilityMass(TInteger x)
    {
        if (x < Minimum) 
            return TReal.NegativeInfinity;
       
        if (TReal.IsZero(Lambda)) 
            return _negativeBinomial.LogProbabilityMass(x);
       
        if (Probability == TReal.One) 
            return _poisson.LogProbabilityMass(x);
       
        return Convolve(x, cumulative: false);
    }

    /// <inheritdoc />
    public override TReal ProbabilityMass(TInteger x) => TReal.Exp(LogProbabilityMass(x));
   
    /// <inheritdoc />
    public override TReal LogCumulativeDistribution(TInteger x)
    {
        if (x < Minimum) 
            return TReal.NegativeInfinity;
        
        if (TReal.IsZero(Lambda))
            return _negativeBinomial.LogCumulativeDistribution(x);
       
        if (Probability == TReal.One) 
            return _poisson.LogCumulativeDistribution(x);
        
        return Convolve(x, cumulative: true);
    }
    /// <inheritdoc />
    public override TReal CumulativeDistribution(TInteger x) 
        => TReal.Exp(LogCumulativeDistribution(x));

    private TReal Convolve(TInteger x, bool cumulative, bool survival = false)
    {
        MathGuard.ThrowIfGreaterThan(BigInteger.CreateChecked(x), new BigInteger(DiscreteMassSeries<TInteger, TReal>.MaximumTerms - 1), MathGuardExceptionKind.Arithmetic, null, "Convolution exceeds the numerical work budget.");
        
        var sum = survival ? _poisson.LogSurvivalFunction(x) : TReal.NegativeInfinity;
      
        for (var k = 0; k <= int.CreateChecked(x); k++)
        {
            var count = TInteger.CreateChecked(k);
            var term = survival ? _negativeBinomial.LogSurvivalFunction(x - count) : cumulative ? _negativeBinomial.LogCumulativeDistribution(x - count) : _negativeBinomial.LogProbabilityMass(x - count);
            sum = LogMath.LogAddExp(sum, _poisson.LogProbabilityMass(count) + term);
        }
        
        return TReal.Min(sum, TReal.Zero);
    }

    /// <summary>
    /// Returns the quantile; nondegenerate convolutions support up to one million terms.
    /// </summary>
    public override TInteger Quantile(TReal p)
    {
        ValidateProbability(p);
        
        if (TReal.IsZero(Lambda)) 
            return _negativeBinomial.Quantile(p);
        
        if (Probability == TReal.One) 
            return _poisson.Quantile(p);
       
        if (TReal.IsZero(p)) 
            return Minimum;
      
        MathGuard.ThrowIfEquals(p, TReal.One, MathGuardExceptionKind.Overflow, nameof(p), "The quantile at probability 1 is infinite.");
        
        var upper = p > TReal.One / Numbers<TReal>.Two;
        var target = upper ? TReal.LogP1(-p) : TReal.Log(p);
       
        return DiscreteMassSeries<TInteger, TReal>.QuantileBySearch(x => upper ? LogSurvivalFunction(x) <= target : LogCumulativeDistribution(x) >= target, Minimum, DiscreteMassSeries<TInteger, TReal>.MaximumTerms - 1);
    }
}