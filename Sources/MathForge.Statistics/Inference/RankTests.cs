using MathForge.Distributions.Univariate.Continuous.Normal;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Statistics.Correlation;

namespace MathForge.Statistics.Inference;

/// <summary>
/// Two-sided normal approximations with tie and continuity corrections.
/// </summary>
public static class RankTests
{
    /// <summary>
    /// Returns U for the first independent sample and the approximate p-value.
    /// </summary>
    public static (double U, double PValue) MannWhitney(ReadOnlySpan<double> x, ReadOnlySpan<double> y)
    {
        MathGuard.ThrowIfEmpty(x);
        MathGuard.ThrowIfEmpty(y);

        double[] pooled = [..x, ..y];
        
        var ranks = FiniteRanks(pooled);
        var u = 0.0;
       
        for (var i = 0; i < x.Length; i++)
            u += ranks[i] - (i + 1);

        var n = (double)pooled.Length;
        var pairs = (double)x.Length * y.Length;
        var variance = pairs / 12 * (n + 1 - TieCorrection(ranks) / (n * (n - 1)));
      
        return (u, Probability(u - pairs / 2, variance));
    }

    /// <summary>
    /// Returns the positive signed-rank sum for paired x minus y, discarding zero differences.
    /// </summary>
    public static (double WPlus, double PValue) Wilcoxon(ReadOnlySpan<double> x, ReadOnlySpan<double> y)
    {
        MathGuard.ThrowIfLengthMismatch(x, y.Length, nameof(y));
        MathGuard.ThrowIfEmpty(x);

        var absolute = new double[x.Length];
        var count = 0;
      
        for (var i = 0; i < x.Length; i++)
        {
            if (!NumericUtils.AreEqual(x[i], y[i]) || !double.IsFinite(x[i]))
                absolute[count++] = Math.Abs(x[i] - y[i]);
        }

        if (count == 0)
            return (0, 1);

        var ranks = FiniteRanks(absolute.AsSpan(0, count));
        var positive = 0.0;
        var index = 0;
      
        for (var i = 0; i < x.Length; i++)
        {
            if (NumericUtils.AreEqual(x[i], y[i]))
                continue;
           
            if (NumericUtils.GreaterThan(x[i], y[i]))
                positive += ranks[index];
           
            index++;
        }

        var n = (double)count;
        var variance = n * (n + 1) * (2 * n + 1) / 24 - TieCorrection(ranks) / 48;
       
        return (positive, Probability(positive - n * (n + 1) / 4, variance));
    }

    private static double[] FiniteRanks(ReadOnlySpan<double> values)
    {
        MathGuard.ThrowIfAnyNotFinite(values);
        return RankCorrelation.Ranks(values);
    }

    private static double TieCorrection(double[] ranks)
    {
        Array.Sort(ranks);
       
        var correction = 0.0;
       
        for (var start = 0; start < ranks.Length;)
        {
            var end = start + 1;
            
            while (end < ranks.Length && NumericUtils.AreEqual(ranks[end], ranks[start]))
                end++;

            var size = (double)(end - start);
           
            correction += size * (size * size - 1);
            start = end;
        }

        return correction;
    }

    private static double Probability(double deviation, double variance)
    {
        if (NumericUtils.LessThanOrEqual(variance, 0))
            return 1;

        var z = Math.Max(0, Math.Abs(deviation) - 0.5) / Math.Sqrt(variance);
        return 2 * StandardNormalFunctions.SurvivalFunction(z);
    }
}
