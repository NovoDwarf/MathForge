using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.StochasticProcesses.CountingProcesses;

/// <summary>
/// Event times generated from independent identically distributed positive waiting times.
/// </summary>
public static class RenewalProcess
{
    /// <summary>
    /// Fills consecutive arrival times after start and returns the last time for continuation.
    /// </summary>
    public static double Fill(IRandom random, Func<IRandom, double> waitingTime, Span<double> arrivals, double start = 0)
    {
        MathGuard.ThrowIfNull(random);
        MathGuard.ThrowIfNull(waitingTime);
       
        MathGuard.ThrowIfNotFinite(start);

        var time = start;
       
        foreach (ref var arrival in arrivals)
        {
            var next = time + waitingTime(random);

            MathGuard.ThrowIfNotFinite(next);
            MathGuard.ThrowIfLessThanOrEqual(next, time, MathGuardExceptionKind.Arithmetic, nameof(next), "Arrival time must increase.");

            arrival = next;
            time = next;
        }

        return time;
    }
}
