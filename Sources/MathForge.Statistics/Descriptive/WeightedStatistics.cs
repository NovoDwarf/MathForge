using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Statistics.Descriptive;

/// <summary>
/// Online population moments with nonnegative observation weights.
/// </summary>
public sealed class WeightedStatistics
{
    private double _mean;
    private double _m2;

    /// <summary>
    /// Sum of all observation weights.
    /// </summary>
    public double TotalWeight { get; private set; }
    
    /// <summary>
    /// Weighted arithmetic mean.
    /// </summary>
    public double Mean => NumericUtils.AreEqual(TotalWeight, 0) ? double.NaN : _mean;
   
    /// <summary>
    /// Weighted squared deviations divided by total weight.
    /// </summary>
    public double PopulationVariance => _m2 / TotalWeight;

    /// <summary>
    /// Accumulates a finite observation. Zero weights have no effect.
    /// </summary>
    public void Add(double value, double weight)
    {
        MathGuard.ThrowIfNotFinite(value);
        MathGuard.ThrowIfNotNonNegativeFinite(weight);

        if (NumericUtils.AreEqual(weight, 0))
            return;

        var total = TotalWeight + weight;

        MathGuard.ThrowIfNotFinite(total);

        var delta = value - _mean;
       
        _mean += delta * (weight / total);
        _m2 += delta * (value - _mean) * weight;
      
        TotalWeight = total;
    }
}
