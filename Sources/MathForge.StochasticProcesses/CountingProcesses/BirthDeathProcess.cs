using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.StochasticProcesses.CountingProcesses;

/// <summary>
/// Continuous-time birth and death jumps on non-negative integers.
/// </summary>
public static class BirthDeathProcess
{
    /// <summary>
    /// Uses total rates at the current state. An absorbing state has infinite waiting time.
    /// </summary>
    public static (long State, double WaitingTime) Next(IRandom random, long current, double birthRate, double deathRate)
    {
        ArgumentNullException.ThrowIfNull(random);
        MathGuard.ThrowIfNegative(current);
        MathGuard.ThrowIfNotNonNegativeFinite(birthRate);
        MathGuard.ThrowIfNotNonNegativeFinite(deathRate);
      
        if (current == 0 && deathRate > 0)
            throw new ArgumentOutOfRangeException(nameof(deathRate));

        var total = birthRate + deathRate;
        if (total == 0)
            return (current, double.PositiveInfinity);
       
        MathGuard.ThrowIfNotFinite(total);

        var waitingTime = ExponentialSampler.Sample(random, total);
       
        return (RandomWalk.Next(random, current, birthRate / total), waitingTime);
    }
}
