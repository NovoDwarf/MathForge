using System.Numerics;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Numerics.Logarithmic;
using MathForge.Random.Abstractions;
using MathForge.Distributions.Univariate.Discrete.Binomial;
using MathForge.Numerics.Constants;

namespace MathForge.Distributions.Univariate.Discrete.FlorySchulz;

/// <summary>
/// Represents chain lengths k with probability mass k p^2 (1-p)^(k-1).
/// </summary>
[Categories("Distributions", "Univariate", "Discrete", "Infinite")]
public class FlorySchulzDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>,
    ILowerBoundedSupport<TInteger>, 
    ISupport<TInteger>,
    IUnivariateMoments<TReal>,
    IMultipleModes<TInteger>,
    IDiscreteHazardFunction<TInteger,TReal>, 
    IProbabilityGeneratingFunction<TReal>
    where TInteger : IBinaryInteger<TInteger>
    where TReal : IFloatingPointIeee754<TReal>
{
    private readonly NegativeBinomialDistribution<TInteger, TReal> _negativeBinomial;

    public FlorySchulzDistribution() : this(TReal.One / Numbers<TReal>.Two) { }

    /// <summary>
    /// Creates the distribution with positive termination probability at most one.
    /// </summary>
    public FlorySchulzDistribution(TReal probability)
    {
        _negativeBinomial = new(Numbers<TReal>.Two, probability);
    }

    /// <summary>Termination probability.</summary>
    public TReal Probability => _negativeBinomial.Probability;
   
    /// <summary>Whether all chains have length one.</summary>
    public bool IsDegenerate => Probability == TReal.One;
  
    /// <inheritdoc />
    public TInteger Minimum => TInteger.One;
    
    /// <inheritdoc />
    public bool Contains(TInteger value) => value >= Minimum && (!IsDegenerate || value == Minimum);
   
    /// <inheritdoc />
    public TReal Mean => _negativeBinomial.Mean + TReal.One;
    
    /// <inheritdoc />
    public TReal Variance => _negativeBinomial.Variance;
    
    /// <inheritdoc />
    public TReal StandardDeviation => _negativeBinomial.StandardDeviation;
   
    /// <inheritdoc />
    public TReal Skewness => _negativeBinomial.Skewness;
   
    /// <inheritdoc />
    public TReal ExcessKurtosis => _negativeBinomial.ExcessKurtosis;
  
    /// <inheritdoc />
    public IReadOnlyList<TInteger> Modes => Array.AsReadOnly(_negativeBinomial.Modes.Select(x => checked(x + TInteger.One)).ToArray());

    /// <inheritdoc />
    public override TInteger Sample(IRandom random) 
        => checked(_negativeBinomial.Sample(random) + Minimum);
    
    /// <inheritdoc />
    public override TReal LogProbabilityMass(TInteger x)
        => x < Minimum ? TReal.NegativeInfinity : _negativeBinomial.LogProbabilityMass(x - Minimum);
    
    /// <inheritdoc />
    public override TReal ProbabilityMass(TInteger x)
        => TReal.Exp(LogProbabilityMass(x));
    
    /// <inheritdoc />
    public TReal LogSurvivalFunction(TInteger x)
    {
        if (x < Minimum) 
            return TReal.Zero;
        
        if (IsDegenerate) 
            return TReal.NegativeInfinity;
        
        var count = TReal.CreateChecked(x);
        var xp = count * Probability;
        
        return count * LogMath.LogP1MinusX(-Probability) + LogMath.LogP1MinusX(xp);
    }
   
    /// <inheritdoc />
    public TReal SurvivalFunction(TInteger x) 
        => TReal.Exp(LogSurvivalFunction(x));
   
    /// <inheritdoc />
    public TReal LogHazardFunction(TInteger x)
        => !Contains(x) ? TReal.NaN : DiscreteProbability.LogHazard(LogProbabilityMass(x), LogSurvivalFunction(x - Minimum));
   
    /// <inheritdoc />
    public TReal HazardFunction(TInteger x) 
        => TReal.Exp(LogHazardFunction(x));
    
    /// <inheritdoc />
    public override TReal CumulativeDistribution(TInteger x) 
        => -TReal.ExpM1(LogSurvivalFunction(x));
    
    /// <inheritdoc />
    public override TReal LogCumulativeDistribution(TInteger x) 
        => TReal.Log(CumulativeDistribution(x));
    
    /// <inheritdoc />
    public override TInteger Quantile(TReal p) 
        => checked(_negativeBinomial.Quantile(p) + Minimum);
    
    /// <inheritdoc />
    public TReal ProbabilityGeneratingFunction(TReal z)
        => z * _negativeBinomial.ProbabilityGeneratingFunction(z);
}
