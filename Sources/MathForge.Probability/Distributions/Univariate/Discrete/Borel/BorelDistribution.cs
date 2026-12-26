using System.Numerics;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Distributions.Univariate.Discrete.Poisson;
using MathForge.Numerics.Constants;

namespace MathForge.Distributions.Univariate.Discrete.Borel;

/// <summary>
/// Represents total progeny of a Poisson Galton-Watson process started with one individual.
/// </summary>
[Categories("Distributions", "Univariate", "Discrete", "Infinite")]
public class BorelDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>,
    ILowerBoundedSupport<TInteger>, 
    ISupport<TInteger>, 
    IMode<TInteger>, 
    IUnivariateMoments<TReal>
    where TInteger : IBinaryInteger<TInteger>
    where TReal : IFloatingPointIeee754<TReal>
{
    public BorelDistribution() : this(TReal.One / Numbers<TReal>.Two) { }

    /// <summary>
    /// Creates a Borel law; one is the critical rate.
    /// </summary>
    public BorelDistribution(TReal lambda)
    {
        MathGuard.ThrowIfNotProbability(lambda);
        Lambda = lambda;
    }

    /// <summary>Poisson offspring rate.</summary>
    public TReal Lambda { get; }
   
    /// <summary>Whether the total progeny is always one.</summary>
    public bool IsDegenerate => TReal.IsZero(Lambda);
   
    /// <inheritdoc />
    public TInteger Minimum => TInteger.One;
   
    /// <inheritdoc />
    public bool Contains(TInteger value) => value >= Minimum && (!IsDegenerate || value == Minimum);
   
    /// <inheritdoc />
    public TInteger Mode => Minimum;
   
    /// <inheritdoc />
    public TReal Mean => TReal.One / (TReal.One - Lambda);
    
    /// <inheritdoc />
    public TReal Variance => Lambda / TReal.Pow(TReal.One - Lambda, Numbers<TReal>.Three);
   
    /// <inheritdoc />
    public TReal StandardDeviation => TReal.Sqrt(Variance);
   
    /// <inheritdoc />
    public TReal Skewness => IsDegenerate || Lambda == TReal.One ? TReal.NaN
        : (TReal.One + Numbers<TReal>.Two * Lambda) / TReal.Sqrt(Lambda * (TReal.One - Lambda));
   
    /// <inheritdoc />
    public TReal ExcessKurtosis => IsDegenerate || Lambda == TReal.One ? TReal.NaN
        : (TReal.One + Lambda * (Numbers<TReal>.Eight + Numbers<TReal>.Six * Lambda)) / (Lambda * (TReal.One - Lambda));

    /// <inheritdoc />
    public override TInteger Sample(IRandom random)
    {
        MathGuard.ThrowIfNull(random);
        var population = TInteger.One;
        var total = TInteger.Zero;
        while (population > TInteger.Zero)
        {
            total = checked(total + population);
            population = PoissonSampler<TReal>.Sample<TInteger>(random, Lambda * TReal.CreateChecked(population));
        }
        return total;
    }
    
    /// <inheritdoc />
    public override TReal LogProbabilityMass(TInteger x)
    {
        if (!Contains(x)) 
            return TReal.NegativeInfinity;
        
        if (IsDegenerate) 
            return TReal.Zero;
        
        var count = TReal.CreateChecked(x);
        return PoissonFunctions.LogProbabilityMass(count - TReal.One, Lambda * count) - TReal.Log(count);
    }

    /// <inheritdoc />
    public override TReal ProbabilityMass(TInteger x) => TReal.Exp(LogProbabilityMass(x));
    
    /// <summary>
    /// Returns logarithmic cumulative probability; the nondegenerate direct sum supports up to one million terms.
    /// </summary>
    public override TReal LogCumulativeDistribution(TInteger x) => IsDegenerate
        ? x < Minimum ? TReal.NegativeInfinity : TReal.Zero
        : DiscreteMassSeries<TInteger, TReal>.LogCumulative(LogProbabilityMass, Minimum, x);
   
    /// <inheritdoc />
    public override TReal CumulativeDistribution(TInteger x) => TReal.Exp(LogCumulativeDistribution(x));
    
    /// <summary>
    /// Returns the quantile using bounded direct summation.
    /// </summary>
    public override TInteger Quantile(TReal p)
    {
        ValidateProbability(p);
        return IsDegenerate ? Minimum : DiscreteMassSeries<TInteger, TReal>.Quantile(LogProbabilityMass, Minimum, p);
    }
}
