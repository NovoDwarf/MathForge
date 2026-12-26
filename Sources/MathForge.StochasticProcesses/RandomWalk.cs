using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.StochasticProcesses;

/// <summary>
/// Nearest-neighbor walk on the integer line.
/// </summary>
public static class RandomWalk
{
    /// <summary>
    /// Moves one unit up or down. Deterministic steps consume no random values.
    /// </summary>
    public static long Next(IRandom random, long current, double upProbability = 0.5)
    {
        ArgumentNullException.ThrowIfNull(random);
        MathGuard.ThrowIfNotInRange(upProbability, 0, 1, MathGuardExceptionKind.OutOfRangeDefault, nameof(upProbability), null);

        var up = upProbability == 1 || (upProbability > 0 && random.NextDouble() < upProbability);
        
        return checked(current + (up ? 1 : -1));
    }
}
