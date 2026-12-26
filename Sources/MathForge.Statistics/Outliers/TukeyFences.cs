using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Statistics.Descriptive;

namespace MathForge.Statistics.Outliers;

/// <summary>
/// Outlier detection using type-7 quartiles.
/// </summary>
public static class TukeyFences
{
    /// <summary>
    /// Returns original indices strictly outside the interquartile fences.
    /// </summary>
    public static int[] Detect(ReadOnlySpan<double> sample, double multiplier = 1.5)
    {
        MathGuard.ThrowIfNotNonNegativeFinite(multiplier);

        var sorted = Quantile.SortedCopy(sample);
        var lower = Quantile.FromSorted(sorted, 0.25);
        var upper = Quantile.FromSorted(sorted, 0.75);
       
        var offset = multiplier * (upper - lower);
        var indices = new List<int>();
      
        for (var i = 0; i < sample.Length; i++)
        {
            if (NumericUtils.LessThan(sample[i], lower - offset) || NumericUtils.GreaterThan(sample[i], upper + offset))
                indices.Add(i);
        }

        return indices.ToArray();
    }
}
