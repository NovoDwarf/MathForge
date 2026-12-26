using MathForge.Numerics.Exceptions;

namespace MathForge.Statistics.Descriptive;

/// <summary>
/// Linearly interpolated sample quantiles (Hyndman–Fan type 7).
/// </summary>
public static class Quantile
{
    /// <summary>
    /// Interpolates at probability times the last index of a sorted copy.
    /// </summary>
    public static double Calculate(ReadOnlySpan<double> samples, double probability)
    {
        MathGuard.ThrowIfNotInRange(probability, 0, 1);

        return FromSorted(SortedCopy(samples), probability);
    }

    internal static double[] SortedCopy(ReadOnlySpan<double> samples)
    {
        MathGuard.ThrowIfEmpty(samples, message: "At least one sample is required.");
        MathGuard.ThrowIfAnyNotFinite(samples, message: "Samples must be finite.");

        var sorted = samples.ToArray();
        Array.Sort(sorted);
       
        return sorted;
    }

    internal static double FromSorted(ReadOnlySpan<double> sorted, double probability)
    {
        var position = probability * (sorted.Length - 1);
        var lower = (int)position;
       
        return double.Lerp(sorted[lower], sorted[(int)Math.Ceiling(position)], position - lower);
    }
}
