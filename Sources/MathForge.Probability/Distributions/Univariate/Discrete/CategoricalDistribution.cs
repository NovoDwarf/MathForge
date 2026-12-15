using System.Numerics;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Functions.Categorical;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Tables;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Discrete;

namespace MathForge.Distributions.Univariate.Discrete;

[Categories("Distributions", "Univariate", "Discrete", "Finite")]
public sealed class CategoricalDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>,
    IUnivariateMoments<TReal>,
    IMultipleModes<TInteger>,
    IBoundedSupport<TInteger>, 
    IDiscreteHazardFunction<TInteger, TReal>,
    IProbabilityGeneratingFunction<TReal>,
    IRawMoments<TReal>,
    ICentralMoments<TReal>,
    IFactorialMoments<TReal>,
    ISupport<TInteger>
    where TInteger : IBinaryInteger<TInteger>
    where TReal : IFloatingPointIeee754<TReal>
{
    private readonly CategoricalTable _table;
    private readonly UnivariateMoments<double> _moments;

    private readonly CategoricalSampler _sampler;
    private readonly IReadOnlyList<TInteger> _modes;

    public CategoricalDistribution() : this([Fractions<TReal>.Half, Fractions<TReal>.Half]) { }

    public CategoricalDistribution(IEnumerable<TReal> weights)
    {
        ArgumentNullException.ThrowIfNull(weights);

        var values = weights
            .Select(static w => double.CreateChecked(w))
            .ToArray();

        _table = new CategoricalTable(values);
        _sampler = new CategoricalSampler(_table);
        
        _ = TInteger.CreateChecked(_table.Count - 1);

        Probabilities = Array.AsReadOnly([.. _table.Probabilities.ToArray().Select(static p => TReal.CreateSaturating(p))]);
        Minimum = TInteger.CreateChecked(_table.Minimum);
        Maximum = TInteger.CreateChecked(_table.Maximum);

        _moments = CategoricalFunctions.CalculateMoments(_table.Probabilities);
        _modes = Array.AsReadOnly(Array.ConvertAll(_table.GetModes(), static k => TInteger.CreateChecked(k)));
    }

    public IReadOnlyList<TReal> Probabilities { get; }

    public int CategoryCount => _table.Count;

    public int ActiveCategoryCount => _table.ActiveCategoryCount;

    public bool IsDegenerate => ActiveCategoryCount == 1;

    public TInteger Minimum { get; }

    public TInteger Maximum { get; }

    public bool Contains(TInteger value) => value >= Minimum && value <= Maximum && _table.ProbabilityMass(int.CreateChecked(value)) > 0.0;

    public TReal Mean => TReal.CreateSaturating(_moments.Mean);

    public TReal Variance => TReal.CreateSaturating(_moments.Variance);

    public TReal StandardDeviation => TReal.CreateSaturating(Math.Sqrt(_moments.Variance));

    public TReal Skewness => TReal.CreateSaturating(_moments.Skewness);

    public TReal ExcessKurtosis => TReal.CreateSaturating(_moments.ExcessKurtosis);

    public IReadOnlyList<TInteger> Modes => _modes;

    public override TInteger Sample(IRandom random)
    {
        ArgumentNullException.ThrowIfNull(random);

        return IsDegenerate ? Minimum : TInteger.CreateChecked(_sampler.Sample(random));
    }

    public override TInteger Quantile(TReal p)
    {
        ValidateProbability(p);

        return TInteger.CreateChecked(_table.Quantile(double.CreateChecked(p)));
    }

    public override TReal ProbabilityMass(TInteger x)
    {
        if (x < Minimum || x > Maximum)
            return TReal.Zero;

        return TReal.CreateSaturating(_table.ProbabilityMass(int.CreateChecked(x)));
    }

    public override TReal LogProbabilityMass(TInteger x)
    {
        if (x < Minimum || x > Maximum)
            return TReal.NegativeInfinity;

        return TReal.CreateSaturating(_table.LogProbabilityMass(int.CreateChecked(x)));
    }

    public override TReal CumulativeDistribution(TInteger x)
    {
        if (x < Minimum)
            return TReal.Zero;

        if (x >= Maximum)
            return TReal.One;

        return TReal.CreateSaturating(_table.CumulativeDistribution(int.CreateChecked(x)));
    }

    public override TReal LogCumulativeDistribution(TInteger x)
    {
        if (x < Minimum)
            return TReal.NegativeInfinity;

        if (x >= Maximum)
            return TReal.Zero;

        return TReal.CreateSaturating(_table.LogCumulativeDistribution(int.CreateChecked(x)));
    }

    public TReal SurvivalFunction(TInteger x)
    {
        if (x < Minimum)
            return TReal.One;

        if (x >= Maximum)
            return TReal.Zero;

        return TReal.CreateSaturating(_table.SurvivalFunction(int.CreateChecked(x)));
    }

    public TReal LogSurvivalFunction(TInteger x)
    {
        if (x < Minimum)
            return TReal.Zero;

        if (x >= Maximum)
            return TReal.NegativeInfinity;

        return TReal.CreateSaturating(_table.LogSurvivalFunction(int.CreateChecked(x)));
    }

    public TReal HazardFunction(TInteger x)
    {
        if (x < Minimum || x > Maximum)
            return TReal.NaN;

        return TReal.CreateSaturating(_table.HazardFunction(int.CreateChecked(x)));
    }
    
    public TReal RawMoment(int order)
        => TReal.CreateSaturating(CategoricalFunctions.RawMoment(_table.Probabilities, order));

    public TReal CentralMoment(int order) 
        => TReal.CreateSaturating(CategoricalFunctions.CentralMoment(_table.Probabilities, _moments.Mean, order));

    public TReal FactorialMoment(int order)
        => TReal.CreateSaturating(CategoricalFunctions.FactorialMoment(_table.Probabilities, order));

    public TReal ProbabilityGeneratingFunction(TReal z)
    {
        if (!TReal.IsFinite(z) || z < TReal.Zero || z > TReal.One)
            throw new ArgumentOutOfRangeException(nameof(z));
        
        return TReal.CreateSaturating(CategoricalFunctions.ProbabilityGeneratingFunction(_table.Probabilities, double.CreateChecked(z)));
    }

    public override string ToString() 
        => $"Categorical Distribution [Categories = {CategoryCount}, Active = {ActiveCategoryCount}]";

    public override bool Equals(object? obj) 
        => obj is CategoricalDistribution<TInteger, TReal> other && _table.Probabilities.SequenceEqual(other._table.Probabilities);

    public override int GetHashCode()
    {
        var hash = new HashCode();

        hash.Add(typeof(CategoricalDistribution<TInteger, TReal>));

        foreach (var probability in _table.Probabilities)
            hash.Add(probability);

        return hash.ToHashCode();
    }
}