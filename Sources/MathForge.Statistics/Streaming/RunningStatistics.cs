using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Statistics.Streaming;

/// <summary>
/// Online moments with pairwise merging. Undefined statistics return NaN.
/// </summary>
public sealed class RunningStatistics<T> where T : IFloatingPointIeee754<T>
{
    /// <summary>
    /// Number of observations.
    /// </summary>
    public long Count { get; private set; }
   
    /// <summary>
    /// Arithmetic mean.
    /// </summary>
    public T Mean => Count == 0 ? T.NaN : _mean;
  
    /// <summary>
    /// Variance with divisor n.
    /// </summary>
    public T PopulationVariance => Count == 0 ? T.NaN : _m2 / T.CreateChecked(Count);
   
    /// <summary>
    /// Variance with divisor n minus one.
    /// </summary>
    public T SampleVariance => Count < 2 ? T.NaN : _m2 / T.CreateChecked(Count - 1);
   
    /// <summary>
    /// Square root of the population variance.
    /// </summary>
    public T PopulationStandardDeviation => T.Sqrt(PopulationVariance);
   
    /// <summary>
    /// Square root of the sample variance.
    /// </summary>
    public T SampleStandardDeviation => T.Sqrt(SampleVariance);

    private T _mean = T.Zero;
    private T _m2 = T.Zero;
    
    /// <summary>
    /// Updates the moments with one finite observation.
    /// </summary>
    public void Add(T value)
    {
        MathGuard.ThrowIfNotFinite(value);

        var count = checked(Count + 1);
        var delta = value - _mean;
       
        _mean += delta / T.CreateChecked(count);
        _m2 += delta * (value - _mean);
      
        Count = count;
    }

    /// <summary>
    /// Combines the moments of two disjoint samples.
    /// </summary>
    public void Merge(RunningStatistics<T> other)
    {
        ArgumentNullException.ThrowIfNull(other);
       
        if (other.Count == 0)
            return;

        if (Count == 0)
        {
            Count = other.Count;
            _mean = other._mean;
            _m2 = other._m2;
            return;
        }

        // Chan's correction accounts for the difference between group means.
        var total = checked(Count + other.Count);
        var fraction = T.CreateChecked(other.Count) / T.CreateChecked(total);
        var delta = other._mean - _mean;
       
        _m2 += other._m2 + delta * delta * (T.CreateChecked(Count) * fraction);
        _mean += delta * fraction;
       
        Count = total;
    }
}
