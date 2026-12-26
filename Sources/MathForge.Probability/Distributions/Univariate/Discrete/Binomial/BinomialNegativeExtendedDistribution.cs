using System.Numerics;
using MathForge.Core.Attributes;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Numerics.Exceptions;
using MathForge.Numerical.SpecialFunctions.Beta;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerics.Summation;
namespace MathForge.Distributions.Univariate.Discrete.Binomial;

/// <summary>Represents the extended negative binomial distribution of negative shape in (-minimum, 1-minimum), as in the extended Panjer family.</summary>
[Categories("Distributions", "Univariate", "Discrete", "Infinite")]
public class BinomialNegativeExtendedDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>, 
    ILowerBoundedSupport<TInteger>, ISupport<TInteger>, 
    IMode<TInteger>, 
    IDiscreteHazardFunction<TInteger,TReal>
    where TInteger : IBinaryInteger<TInteger>
    where TReal : IFloatingPointIeee754<TReal>
{
    private readonly TReal _a;
    private readonly TReal _logQ;
    private readonly TReal _logNormalizer;

    /// <summary>
    /// Creates a one-truncated extended negative binomial with shape -1/2 and probability 1/2.
    /// </summary>
    public BinomialNegativeExtendedDistribution() : this(TInteger.One, -TReal.One / Numbers<TReal>.Two, TReal.One / Numbers<TReal>.Two) { }

    /// <summary>
    /// Creates an extended negative binomial law on minimum, minimum+1, ... . Probability belongs to [0, 1).
    /// </summary>
    public BinomialNegativeExtendedDistribution(TInteger minimum, TReal shape, TReal probability)
    {
        MathGuard.ThrowIfNegativeOrZero(minimum);
        MathGuard.ThrowIfNotFinite(shape);
        MathGuard.ThrowIfLessThanOrEqual(shape, -TReal.CreateChecked(minimum));
        MathGuard.ThrowIfGreaterThanOrEqual(shape, TReal.One - TReal.CreateChecked(minimum));
        MathGuard.ThrowIfNotProbability(probability);
        MathGuard.ThrowIfEquals(probability, TReal.One);
       
        Minimum = minimum;
        Shape = shape;
        Probability = probability;
      
        _a = shape + TReal.CreateChecked(minimum);
        _logQ = TReal.LogP1(-probability);
        _logNormalizer = TReal.Log(Normalizer());
    }

    /// <summary>Lower bound of the support.</summary>
    public TInteger Minimum { get; }
   
    /// <summary>Negative shape parameter.</summary>
    public TReal Shape { get; }
  
    /// <summary>Tempering probability.</summary>
    public TReal Probability { get; }
    
    /// <inheritdoc />
    public TInteger Mode => Minimum;

    /// <inheritdoc />
    public bool Contains(TInteger value) 
        => value >= Minimum;
    
    /// <inheritdoc />
    public override TReal LogProbabilityMass(TInteger x) => x < Minimum
        ? TReal.NegativeInfinity : LogWeight(x) - _logNormalizer;
    
    /// <inheritdoc />
    public override TReal ProbabilityMass(TInteger x) 
        => TReal.Exp(LogProbabilityMass(x));

    private TReal LogCriticalSurvival(TInteger x)
    {
        // At p=0 the sum of the remaining positive terms has a closed form.
        var index = TReal.CreateChecked(x - Minimum) + TReal.One;
        return LogBetaRatioFunction.Calculate(_a, TReal.CreateChecked(Minimum) - _a, index);
    }

    /// <inheritdoc />
    public TReal LogSurvivalFunction(TInteger x)
    {
        if (x < Minimum)
            return TReal.Zero;
       
        if (TReal.IsZero(Probability))
            return LogCriticalSurvival(x);
      
        var sum = TReal.NegativeInfinity;
        var value = x;
        var logTolerance = TReal.Log(TReal.BitIncrement(TReal.One) - TReal.One);
     
        for (var index = 0; index < DiscreteMassSeries<TInteger, TReal>.MaximumTerms; index++)
        {
            value = checked(value + TInteger.One);
            
            var term = LogProbabilityMass(value);
           
            sum = LogMath.LogAddExp(sum, term);
           
            // The mass ratio is bounded by the geometric tempering factor.
            if (term + _logQ - TReal.Log(Probability) <= sum + logTolerance)
                return TReal.Min(TReal.Zero, sum);
        }
        throw new ArithmeticException("Extended negative binomial survival exceeds the numerical work budget.");
    }

    /// <inheritdoc />
    public TReal SurvivalFunction(TInteger x)
        => TReal.Exp(LogSurvivalFunction(x));
    
    /// <inheritdoc />
    public TReal LogHazardFunction(TInteger x) 
        => !Contains(x) ? TReal.NaN : x == Minimum ? LogProbabilityMass(x) : DiscreteProbability.LogHazard(LogProbabilityMass(x), LogSurvivalFunction(x - TInteger.One));
   
    /// <inheritdoc />
    public TReal HazardFunction(TInteger x) 
        => TReal.Exp(LogHazardFunction(x));

    /// <summary>Returns logarithmic cumulative probability. For positive tempering, supports up to one million summed terms.</summary>
    public override TReal LogCumulativeDistribution(TInteger x) => x < Minimum ? TReal.NegativeInfinity
        : TReal.IsZero(Probability) ? TReal.Log(-TReal.ExpM1(LogCriticalSurvival(x))) : DiscreteMassSeries<TInteger, TReal>.LogCumulative(LogProbabilityMass, Minimum, x);
  
    /// <inheritdoc />
    public override TReal CumulativeDistribution(TInteger x) => TReal.IsZero(Probability) && x >= Minimum
        ? -TReal.ExpM1(LogCriticalSurvival(x)) : TReal.Exp(LogCumulativeDistribution(x));

    /// <summary>Inverts the CDF by bounded direct summation, or by search up to Int32.MaxValue in the critical case.</summary>
    public override TInteger Quantile(TReal p)
    {
        ValidateProbability(p);
        
        if (!TReal.IsZero(Probability))
            return DiscreteMassSeries<TInteger, TReal>.Quantile(LogProbabilityMass, Minimum, p);
       
        if (TReal.IsZero(p)) 
            return Minimum;
       
        MathGuard.ThrowIfEquals(p, TReal.One, MathGuardExceptionKind.Overflow, nameof(p), "The quantile at probability 1 is infinite.");
       
        var target = TReal.LogP1(-p);
        return DiscreteMassSeries<TInteger, TReal>.QuantileBySearch(x => LogCriticalSurvival(x) <= target, Minimum);
    }
    
    
    private TReal Normalizer()
    {
        if (TReal.IsZero(Probability))
            return TReal.CreateChecked(Minimum) / (TReal.CreateChecked(Minimum) - _a);
       
        if (Minimum == TInteger.One)
            return -TReal.ExpM1(-Shape * TReal.Log(Probability)) / (-Shape * (TReal.One - Probability));

        // Positive terms avoid cancellation of alternating generalized binomial coefficients.
        var sum = new CompensatedSum<TReal>();
        var term = TReal.One;
        
        sum.Add(term);
       
        for (var index = 1; index < DiscreteMassSeries<TInteger, TReal>.MaximumTerms; index++)
        {
            term *= (TReal.CreateChecked(index - 1) + _a) / (TReal.CreateChecked(Minimum) + TReal.CreateChecked(index)) * (TReal.One - Probability);
            sum.Add(term);
           
            var geometricBound = (TReal.One - Probability) / Probability;
            var powerBound = (TReal.CreateChecked(Minimum) + TReal.CreateChecked(index)) / (TReal.CreateChecked(Minimum) - _a) - TReal.One;
           
            if (term * TReal.Min(geometricBound, powerBound) <= (TReal.BitIncrement(TReal.One) - TReal.One) * Numbers<TReal>.Eight * sum.Value)
                return sum.Value;
        }
        throw new ArithmeticException("Extended negative binomial normalization exceeds the numerical work budget.");
    }

    private TReal LogWeight(TInteger x)
    {
        var index = TReal.CreateChecked(x - Minimum);
       
        return TReal.IsZero(index) ? TReal.Zero : index * _logQ + LogBetaRatioFunction.Calculate(_a, TReal.CreateChecked(Minimum) + TReal.One - _a, index);
    }
}