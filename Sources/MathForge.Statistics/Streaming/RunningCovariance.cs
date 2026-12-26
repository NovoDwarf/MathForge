using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Statistics.Streaming;

/// <summary>Paired online moments. Undefined estimates return NaN.</summary>
public sealed class RunningCovariance<T> where T : IFloatingPointIeee754<T>
{
    private readonly RunningStatistics<T> _x = new();
    private readonly RunningStatistics<T> _y = new();
    
    /// <summary>
    /// Number of observed pairs.
    /// </summary>
    public long Count => _x.Count;
   
    /// <summary>
    /// Covariance with divisor n.
    /// </summary>
    public T PopulationCovariance => Count == 0 ? T.NaN : _cross / T.CreateChecked(Count);
    
    /// <summary>
    /// Covariance with divisor n minus one.
    /// </summary>
    public T SampleCovariance => Count < 2 ? T.NaN : _cross / T.CreateChecked(Count - 1);
   
    /// <summary>
    /// Pearson correlation, undefined for constant samples.
    /// </summary>
    public T Correlation => PopulationCovariance / _x.PopulationStandardDeviation / _y.PopulationStandardDeviation;
   
    /// <summary>
    /// Least-squares slope of y on x, undefined for constant x.
    /// </summary>
    public T Slope => PopulationCovariance / _x.PopulationVariance;
   
    /// <summary>
    /// Intercept of the fitted line.
    /// </summary>
    public T Intercept => T.FusedMultiplyAdd(-Slope, _x.Mean, _y.Mean);

    internal T PredictorMean => _x.Mean;
    
    internal T PredictorVariance => _x.PopulationVariance;
    
    private T _cross = T.Zero;
    
    /// <summary>
    /// Updates the paired moments with one finite observation.
    /// </summary>
    public void Add(T x, T y)
    {
        MathGuard.ThrowIfNotFinite(y);

        var delta = Count == 0 ? T.Zero : x - _x.Mean;
        
        _x.Add(x);
        _y.Add(y);
        _cross += delta * (y - _y.Mean);
    }
}
