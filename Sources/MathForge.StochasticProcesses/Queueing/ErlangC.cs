using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.StochasticProcesses.Queueing;

/// <summary>
/// Steady-state M/M/c queue with unlimited waiting room and identical servers.
/// </summary>
public static class ErlangC
{
    /// <summary>
    /// Returns utilization, delay probability and mean times and counts. Service rate is per server.
    /// </summary>
    public static (double Utilization, double DelayProbability, double QueueTime, double SystemTime, double QueueLength, double SystemSize) Calculate(double arrivalRate, double serviceRate, int servers = 1)
    {
        MathGuard.ThrowIfNegativeOrZero(servers);
        MathGuard.ThrowIfNotPositiveFinite(serviceRate);
        MathGuard.ThrowIfNotNonNegativeFinite(arrivalRate);
       
        if (NumericUtils.GreaterThanOrEqual(arrivalRate / serviceRate, servers))
            throw new ArgumentOutOfRangeException(nameof(arrivalRate), "A stable queue requires load below capacity.");

        var load = arrivalRate / serviceRate;
        var utilization = load / servers;
        
        // Erlang B recursion avoids factorials and powers in the Erlang C formula.
        var blocking = 1.0;
       
        for (var i = 0; i < servers; i++)
        {
            var product = load * blocking;
            blocking = product / (i + 1 + product);
        }

        var delay = blocking / (1 - utilization + utilization * blocking);
        var waiting = delay / (servers - load) / serviceRate;
        var total = waiting + 1 / serviceRate;
        
        return (utilization, delay, waiting, total, arrivalRate * waiting, arrivalRate * total);
    }
}
