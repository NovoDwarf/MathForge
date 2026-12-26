using System.Numerics;
using MathForge.Core.Attributes;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Intervals;
using MathForge.Characteristics.Support;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Summation;
using MathForge.Random.Abstractions;
using MathForge.Numerics.Tables;
namespace MathForge.Distributions.Univariate.Discrete.FractalParabolic;

/// <summary>
/// Represents a normalized finite rank law whose log weights are quadratic in the log of rank.
/// </summary>
[Categories("Distributions", "Univariate", "Discrete", "Finite")]
public class FractalParabolicDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>,
    IDiscreteIntervalSupport<TInteger>, 
    IMultipleModes<TInteger>, 
    IUnivariateMoments<TReal>, 
    IDiscreteHazardFunction<TInteger,TReal>
    where TInteger : IBinaryInteger<TInteger>
    where TReal : IFloatingPointIeee754<TReal>
{
    private readonly CategoricalTable<TReal> _table;
    private readonly TReal _logNormalizer;

    /// <summary>
    /// Creates the one-rank degenerate special case.
    /// </summary>
    public FractalParabolicDistribution() : this(1, TReal.Zero, TReal.Zero) { }

    /// <summary>
    /// Creates a finite ranked population. The log weight of rank r equals slope*log(r) + curvature*log(r)^2.
    /// </summary>
    public FractalParabolicDistribution(int count, TReal slope, TReal curvature)
    {
        MathGuard.ThrowIfNegativeOrZero(count);
        MathGuard.ThrowIfNotFinite(slope);
        MathGuard.ThrowIfNotFinite(curvature);
        MathGuard.ThrowIfGreaterThan(slope, TReal.Zero);
        MathGuard.ThrowIfGreaterThan(curvature, TReal.Zero);
        
        Slope = slope;
        Curvature = curvature;
        
        _ = TInteger.CreateChecked(count);
       
        var weights = new TReal[count];
        
        for (var index = 0; index < count; index++)
        {
            var logRank = TReal.Log(TReal.CreateChecked(index + 1));
            weights[index] = TReal.Exp(slope * logRank + curvature * logRank * logRank);
        }
        
        _table = new CategoricalTable<TReal>(weights);
        _logNormalizer = -TReal.Log(_table.ProbabilityMass(0));
    }

    /// <summary>Number of ranks.</summary>
    public int Count => _table.Count;
   
    /// <summary>Nonpositive logarithmic slope.</summary>
    public TReal Slope { get; }

    /// <summary>Nonpositive logarithmic curvature.</summary>
    public TReal Curvature { get; }
   
    /// <inheritdoc />
    public TInteger Minimum => TInteger.One;
   
    /// <inheritdoc />
    public TInteger Maximum => TInteger.CreateChecked(Count);
    
    /// <inheritdoc />
    public DiscreteInterval<TInteger> Support => DiscreteInterval.Closed(Minimum, Maximum);

    /// <summary>Whether the law is supported on only one rank.</summary>
    public bool IsDegenerate => Count == 1;
  
    /// <inheritdoc />
    public IReadOnlyList<TInteger> Modes => TReal.IsZero(Slope) && TReal.IsZero(Curvature)
        ? Array.AsReadOnly(Enumerable.Range(1, Count).Select(static value => TInteger.CreateChecked(value)).ToArray())
        : Array.AsReadOnly([Minimum]);
    
    /// <inheritdoc />
    public TReal Mean => Moment(1, TReal.Zero);
   
    /// <inheritdoc />
    public TReal Variance => Moment(2, Mean);
   
    /// <inheritdoc />
    public TReal StandardDeviation => TReal.Sqrt(Variance);
    
    /// <inheritdoc />
    public TReal Skewness => IsDegenerate ? TReal.NaN : Moment(3, Mean) / TReal.Pow(StandardDeviation, Numbers<TReal>.Three);
   
    /// <inheritdoc />
    public TReal ExcessKurtosis => IsDegenerate ? TReal.NaN : Moment(4, Mean) / (Variance * Variance) - Numbers<TReal>.Three;
       
    /// <inheritdoc />
    public bool Contains(TInteger value)
        => value >= Minimum && value <= Maximum;
    
    /// <inheritdoc />
    public override TInteger Sample(IRandom random) 
        => TInteger.CreateChecked(_table.Sample(random) + 1);
    
    /// <inheritdoc />
    public override TReal ProbabilityMass(TInteger x) 
        => !Contains(x) ? TReal.Zero : _table.ProbabilityMass(int.CreateChecked(x) - 1);
    
    /// <inheritdoc />
    public override TReal LogProbabilityMass(TInteger x)
    {
        if (!Contains(x))
            return TReal.NegativeInfinity;
        
        var logRank = TReal.Log(TReal.CreateChecked(x));
        
        return Slope * logRank + Curvature * logRank * logRank - _logNormalizer;
    }
    
    /// <inheritdoc />
    public override TReal CumulativeDistribution(TInteger x)
        => x < Minimum ? TReal.Zero : x >= Maximum ? TReal.One : _table.CumulativeDistribution(int.CreateChecked(x) - 1);
    
    /// <inheritdoc />
    public override TReal LogCumulativeDistribution(TInteger x) 
        => x < Minimum ? TReal.NegativeInfinity : x >= Maximum ? TReal.Zero : _table.LogCumulativeDistribution(int.CreateChecked(x) - 1);
    
    /// <inheritdoc />
    public TReal SurvivalFunction(TInteger x) 
        => x < Minimum ? TReal.One : x >= Maximum ? TReal.Zero : _table.SurvivalFunction(int.CreateChecked(x) - 1);
    
    /// <inheritdoc />
    public TReal LogSurvivalFunction(TInteger x)
        => x < Minimum ? TReal.Zero : x >= Maximum ? TReal.NegativeInfinity : _table.LogSurvivalFunction(int.CreateChecked(x) - 1);
    
    /// <inheritdoc />
    public TReal LogHazardFunction(TInteger x) 
        => !Contains(x) ? TReal.NaN : x == Maximum ? TReal.Zero : DiscreteProbability.LogHazard(LogProbabilityMass(x), LogSurvivalFunction(x - TInteger.One));
    
    /// <inheritdoc />
    public TReal HazardFunction(TInteger x)
        => TReal.Exp(LogHazardFunction(x));
   
    /// <inheritdoc />
    public override TInteger Quantile(TReal p)
    {
        ValidateProbability(p);
        return p == TReal.One ? Maximum : TInteger.CreateChecked(_table.Quantile(p) + 1);
    }
    
    private TReal Moment(int order, TReal center)
    {
        var sum = new CompensatedSum<TReal>();
        for (var index = 0; index < Count; index++)
            sum.Add(_table.ProbabilityMass(index) * TReal.Pow(TReal.CreateChecked(index + 1) - center, TReal.CreateChecked(order)));
        return sum.Value;
    }
}