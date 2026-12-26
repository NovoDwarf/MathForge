using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Statistics.Streaming;

namespace MathForge.Statistics.Correlation;

/// <summary>
/// Rank correlations for paired finite observations. Constant samples return NaN.
/// </summary>
public static class RankCorrelation
{
    /// <summary>
    /// Computes Pearson correlation of average ranks for tied observations.
    /// </summary>
    public static double Spearman(ReadOnlySpan<double> x, ReadOnlySpan<double> y)
    {
        Validate(x, y);
        
        var first = Ranks(x);
        var second = Ranks(y);
        var moments = new RunningCovariance<double>();
        
        for (var i = 0; i < first.Length; i++)
            moments.Add(first[i], second[i]);

        return moments.Correlation;
    }

    internal static double[] Ranks(ReadOnlySpan<double> sample)
    {
        var sorted = sample.ToArray();
        var indices = Enumerable.Range(0, sorted.Length).ToArray();
       
        Array.Sort(sorted, indices);
       
        var ranks = new double[sorted.Length];
        var start = 0;
       
        while (start < sorted.Length)
        {
            var end = start + 1;
            
            while (end < sorted.Length && NumericUtils.AreEqual(sorted[end], sorted[start]))
                end++;

            var rank = start + (end - start + 1) * 0.5;
            
            while (start < end)
            {
                ranks[indices[start]] = rank;
                start++;
            }
        }

        return ranks;
    }

    /// <summary>
    /// Computes Kendall tau-b with tie correction in quadratic time and constant space.
    /// </summary>
    public static double KendallTauB(ReadOnlySpan<double> x, ReadOnlySpan<double> y)
    {
        Validate(x, y);
        
        long score = 0;
        long distinctX = 0;
        long distinctY = 0;
        
        for (var i = 0; i < x.Length; i++)
        for (var j = 0; j < i; j++)
        {
            var a = x[i].CompareTo(x[j]);
            var b = y[i].CompareTo(y[j]);
                
            score += a * b;
                
            distinctX += Math.Abs(a);
            distinctY += Math.Abs(b);
        }

        return score / Math.Sqrt((double)distinctX * distinctY);
    }

    private static void Validate(ReadOnlySpan<double> x, ReadOnlySpan<double> y)
    {
        MathGuard.ThrowIfLengthMismatch(x, y.Length, nameof(x), "At least two matched pairs are required.");
        MathGuard.ThrowIfLessThan(x.Length, 2, nameof(x), "At least two matched pairs are required.");

        for (var i = 0; i < x.Length; i++)
        {
            MathGuard.ThrowIfNotFinite(x[i], nameof(x), "Both samples must be finite.");
            MathGuard.ThrowIfNotFinite(y[i], nameof(y), "Both samples must be finite.");
        }
    }
}
