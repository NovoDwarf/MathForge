using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Statistics.Descriptive;

namespace MathForge.Statistics.Resampling;

/// <summary>
/// Non-parametric resampling with replacement.
/// </summary>
public static class Bootstrap
{
    /// <summary>
    /// Returns a central percentile interval for a user-supplied statistic.
    /// </summary>
    public static (double Lower, double Upper) PercentileInterval(ReadOnlySpan<double> sample, Func<ReadOnlySpan<double>, double> statistic, IRandom random, int replicates = 2000, double confidence = 0.95)
    {
        MathGuard.ThrowIfNull(statistic);
        MathGuard.ThrowIfNull(random);
        MathGuard.ThrowIfLessThan(replicates, 2);
      
        if (NumericUtils.LessThanOrEqual(confidence, 0d) || NumericUtils.GreaterThanOrEqual(confidence, 1d))
            throw new ArgumentOutOfRangeException(nameof(confidence));

        MathGuard.ThrowIfEmpty(sample, message: "A sample is required.");
        MathGuard.ThrowIfAnyNotFinite(sample, message: "Expected finite observations.");

        var estimates = new double[replicates];
        var buffer = new double[sample.Length];
       
        for (var i = 0; i < estimates.Length; i++)
        {
            for (var j = 0; j < buffer.Length; j++)
                buffer[j] = sample[random.Next(sample.Length)];

            estimates[i] = statistic(buffer);

            MathGuard.ThrowIfNotFinite(estimates[i], paramName: nameof(estimates), message: "Nonfinite bootstrap statistic.");
        }

        Array.Sort(estimates);
       
        var tail = (1 - confidence) / 2;
       
        return (Quantile.FromSorted(estimates, tail), Quantile.FromSorted(estimates, 1 - tail));
    }
}
