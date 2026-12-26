using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.Numerics.Exceptions;

namespace MathForge.Statistics.Streaming;

/// <summary>Time-based exponential weighting and updates of exponentially weighted population moments.</summary>
public static class ExponentialSmoothing
{
    /// <summary>Returns the weight of a new observation after the elapsed interval.</summary>
    /// <param name="elapsed">Nonnegative elapsed time.</param>
    /// <param name="halfLife">Positive half-life, in the same units as elapsed time.</param>
    public static double Weight(double elapsed, double halfLife)
    {
        MathGuard.ThrowIfNotNonNegativeFinite(elapsed);
        MathGuard.ThrowIfNotFinite(halfLife);
        MathGuard.ThrowIfNegativeOrZero(halfLife);

        return StandardExponentialFunctions.CumulativeDistribution(Math.Log(2) * (elapsed / halfLife));
    }

    /// <summary>Updates the weighted mean and central population variance with one observation.</summary>
    /// <param name="mean">Previous finite mean.</param>
    /// <param name="variance">Previous finite nonnegative population variance.</param>
    /// <param name="sample">New finite observation.</param>
    /// <param name="weight">Weight of the observation in [0, 1].</param>
    /// <exception cref="ArithmeticException">Updated moments exceed the representable range.</exception>
    public static (double Mean, double Variance) Update(double mean, double variance, double sample, double weight)
    {
        MathGuard.ThrowIfNotFinite(mean);
        MathGuard.ThrowIfNotFinite(sample);
        MathGuard.ThrowIfNotNonNegativeFinite(variance);
        MathGuard.ThrowIfNotProbability(weight);

        switch (weight)
        {
            case 0: return (mean, variance);
            case 1: return (sample, 0);
        }

        var complement = 1 - weight;
        var delta = sample - mean;
        var finiteDifference = double.IsFinite(delta);
       
        var nextMean = finiteDifference
            ? Math.FusedMultiplyAdd(weight, delta, mean)
            : complement * mean + weight * sample;

        // Scale the difference before squaring it; subtract scaled endpoints if necessary.
        var scale = Math.Sqrt(weight) * Math.Sqrt(complement);
        var scaledDelta = finiteDifference ? scale * delta : scale * sample - scale * mean;
        var nextVariance = Math.FusedMultiplyAdd(scaledDelta, scaledDelta, complement * variance);

        MathGuard.ThrowIfNotFinite(nextMean, MathGuardExceptionKind.Arithmetic, null, "Weighted mean exceeded the numeric range.");
        MathGuard.ThrowIfNotFinite(nextVariance, MathGuardExceptionKind.Arithmetic, null, "Weighted variance exceeded the numeric range.");

        return (nextMean, nextVariance);
    }
}
