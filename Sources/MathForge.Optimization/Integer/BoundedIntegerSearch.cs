using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Optimization.Results;

namespace MathForge.Optimization.Integer;

/// <summary>Branch-and-bound search over bounded nonnegative integer variables.</summary>
public static class BoundedIntegerSearch
{
    /// <summary>Maximizes an exact linear objective under a downward-closed feasibility constraint.</summary>
    /// <param name="bounds">Nonnegative upper bound for each variable.</param>
    /// <param name="profits">Objective coefficient for each variable.</param>
    /// <param name="feasible">Deterministic feasibility predicate. Reducing any feasible count must preserve feasibility.</param>
    /// <param name="nodeLimit">Maximum number of expanded search nodes.</param>
    /// <returns>The best feasible solution found and whether optimality was established.</returns>
    public static IntegerSolution Maximize(int[] bounds, BigInteger[] profits,
        Func<ReadOnlySpan<int>, bool> feasible, int nodeLimit = 2048)
    {
        MathGuard.ThrowIfNull(bounds);
        MathGuard.ThrowIfNull(profits);
        MathGuard.ThrowIfNull(feasible);
        MathGuard.ThrowIfNegativeOrZero(nodeLimit);
        MathGuard.ThrowIfNotEquals(bounds.Length, profits.Length, MathGuardExceptionKind.Argument, nameof(bounds), "Expected one bound for each variable.");
        MathGuard.ThrowIfAnyNotNonNegativeFinite(bounds.AsSpan(), MathGuardExceptionKind.Argument, nameof(bounds), "Bounds must be nonnegative.");

        var counts = new int[bounds.Length];
        MathGuard.ThrowIfFalse(feasible(counts), MathGuardExceptionKind.Argument, nameof(feasible), "The zero vector must be feasible.");

        var best = new int[counts.Length];
        var bestValue = BigInteger.Zero;
        var suffix = new BigInteger[counts.Length + 1];

        for (var index = counts.Length - 1; index >= 0; index--)
            suffix[index] = suffix[index + 1] + BigInteger.Max(BigInteger.Zero, profits[index]) * bounds[index];

        var remaining = nodeLimit;
        Search(0, BigInteger.Zero);

        return new IntegerSolution(best, bestValue, remaining >= 0);

        void Search(int index, BigInteger value)
        {
            if (value > bestValue)
            {
                bestValue = value;
                counts.CopyTo(best, 0);
            }

            if (value + suffix[index] <= bestValue || --remaining < 0)
                return;

            var low = 0;
            var high = profits[index] > BigInteger.Zero ? bounds[index] : 0;

            while (low < high)
            {
                var middle = high - (high - low) / 2;
                counts[index] = middle;

                if (feasible(counts))
                    low = middle;
                else
                    high = middle - 1;
            }

            for (var count = low; count >= 0 && remaining >= 0; count--)
            {
                var next = value + profits[index] * count;
                if (next + suffix[index + 1] <= bestValue)
                    break;

                counts[index] = count;
                Search(index + 1, next);
            }

            counts[index] = 0;
        }
    }
}
