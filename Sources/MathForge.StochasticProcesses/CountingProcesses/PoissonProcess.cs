using System.Numerics;
using MathForge.Distributions.Univariate.Discrete.Poisson;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.StochasticProcesses.CountingProcesses;

/// <summary>
/// Independent increments of a homogeneous Poisson process.
/// </summary>
public static class PoissonProcess
{
    /// <summary>
    /// Samples the number of arrivals over an interval at a constant rate.
    /// </summary>
    public static long Increment<T>(IRandom random, T rate, T elapsed) where T : IFloatingPointIeee754<T>
    {
        ArgumentNullException.ThrowIfNull(random);
        MathGuard.ThrowIfNotNonNegativeFinite(rate);
        MathGuard.ThrowIfNotNonNegativeFinite(elapsed);

        return PoissonSampler<T>.Sample<long>(random, rate * elapsed);
    }
}
