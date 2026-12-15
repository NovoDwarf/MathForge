using System.Numerics;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Functions.Geometric;
using MathForge.Numerics.Constants;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Discrete;

namespace MathForge.Distributions.Univariate.Discrete;

[Categories("Distributions", "Univariate", "Discrete", "Infinite")]
public sealed class GeometricDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>,
    IUnivariateMoments<TReal>,
    IMode<TInteger>,
    ILowerBoundedSupport<TInteger>,
    ISurvivalFunction<TInteger, TReal>,
    IProbabilityGeneratingFunction<TReal>,
    ICumulants<TReal>,
    ISupport<TInteger>
    where TInteger : IBinaryInteger<TInteger>
    where TReal : IFloatingPointIeee754<TReal>
{
    private readonly GeometricFunctions<TInteger, TReal> _functions;

    public GeometricDistribution() : this(Fractions<TReal>.Half) { }
    
    public GeometricDistribution(TReal probability)
    {
        if (!TReal.IsFinite(probability) || probability <= TReal.Zero || probability > TReal.One)
            throw new ArgumentOutOfRangeException(nameof(probability), "Probability must be finite and in (0, 1].");
        
        Probability = probability;

        _functions = new GeometricFunctions<TInteger, TReal>(probability);
    }

    public TReal Probability { get; }

    public TReal P => Probability;

    public TReal Q => _functions.Q;

    public bool IsDegenerate => _functions.IsDegenerate;

    public TInteger Minimum => TInteger.One;

    public bool Contains(TInteger value) => value >= Minimum && (!IsDegenerate || value == Minimum);

    public TInteger Mode => TInteger.One;

    public TReal Mean => _functions.Mean;

    public TReal Variance => _functions.Variance;

    public TReal StandardDeviation => _functions.StandardDeviation;

    public TReal Skewness => _functions.Skewness;

    public TReal ExcessKurtosis => _functions.ExcessKurtosis;

    public override TInteger Sample(IRandom random) 
        => GeometricSampler.Sample<TInteger, TReal>(random, P);
    

    public override TInteger Quantile(TReal p)
    {
        ValidateProbability(p);

        return _functions.Quantile(p);
    }

    public override TReal ProbabilityMass(TInteger x) 
        => _functions.ProbabilityMass(x);

    public override TReal LogProbabilityMass(TInteger x)
        => _functions.LogProbabilityMass(x);

    public override TReal CumulativeDistribution(TInteger x)
        => _functions.CumulativeDistribution(x);

    public override TReal LogCumulativeDistribution(TInteger x)
        => _functions.LogCumulativeDistribution(x);

    public TReal SurvivalFunction(TInteger x)
        => _functions.SurvivalFunction(x);

    public TReal LogSurvivalFunction(TInteger x)
        => _functions.LogSurvivalFunction(x);

    public TReal ProbabilityGeneratingFunction(TReal z)
        => _functions.ProbabilityGeneratingFunction(z);

    public TReal Cumulant(int order)
        => _functions.Cumulant(order);

    public override string ToString() 
        => $"Geometric Distribution [Probability = {Probability}]";

    public override bool Equals(object? obj)
        => obj is GeometricDistribution<TInteger, TReal> other && Probability.Equals(other.Probability);

    public override int GetHashCode()
        => HashCode.Combine(typeof(GeometricDistribution<TInteger, TReal>), Probability);
}