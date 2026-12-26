using System.Numerics;
using MathForge.LinearAlgebra.Matrices;
using MathForge.Numerical.LinearAlgebra.Decompositions;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.StochasticProcesses;

/// <summary>
/// Finite chain analysis in transition matrix order.
/// </summary>
public static class MarkovChainAnalysis
{
    /// <summary>
    /// Solves the balance equations with unit total mass. Requires a unique stationary law.
    /// </summary>
    public static T[] StationaryDistribution<T>(this TransitionMatrix<T> transitions) where T : IFloatingPointIeee754<T>
    {
        MathGuard.ThrowIfNull(transitions);
       
        var n = transitions.Size;
        var system = new Matrix<T>(n + 1, n);
        var target = new T[n + 1];
        
        Array.Fill(target, T.Zero);
       
        target[n] = T.One;
       
        for (var i = 0; i < n; i++)
        {
            var row = transitions.GetRow(i);
            var total = Sum(row);
           
            for (var j = 0; j < n; j++)
                system[j, i] = row[j] / total;

            system[i, i] -= T.One;
            system[n, i] = T.One;
        }

        return QrDecomposition<T>.Factor(system).Solve(target);
    }

    /// <summary>
    /// Expected steps to any absorbing state. Every state must reach absorption almost surely.
    /// </summary>
    public static T[] MeanAbsorptionTimes<T>(this TransitionMatrix<T> transitions) where T : IFloatingPointIeee754<T>
    {
        MathGuard.ThrowIfNull(transitions);
        return SolveAbsorption(transitions, null);
    }

    /// <summary>
    /// Probability of eventual absorption at the specified absorbing state from each start.
    /// </summary>
    public static T[] AbsorptionProbabilities<T>(this TransitionMatrix<T> transitions, int destination) where T : IFloatingPointIeee754<T>
    {
        MathGuard.ThrowIfNull(transitions);
        MathGuard.ThrowIfNegative(destination);
        MathGuard.ThrowIfGreaterThanOrEqual(destination, transitions.Size);
       
        return SolveAbsorption(transitions, destination);
    }

    private static T[] SolveAbsorption<T>(TransitionMatrix<T> transitions, int? destination) where T : IFloatingPointIeee754<T>
    {
        var n = transitions.Size;
        var system = Matrix<T>.Identity(n);
        var target = new T[n];
       
        for (var i = 0; i < n; i++)
        {
            var row = transitions.GetRow(i);
            var total = Sum(row);
            var absorbing = true;
          
            for (var j = 0; j < n; j++)
            {
                if (i != j && NumericUtils.GreaterThan(row[j], T.Zero))
                    absorbing = false;
            }

            if (absorbing)
            {
                target[i] = destination == i ? T.One : T.Zero;
                continue;
            }

            if (destination == i)
                throw new ArgumentException("Destination must be absorbing.", nameof(destination));

            target[i] = destination.HasValue ? T.Zero : T.One;

            for (var j = 0; j < n; j++)
                system[i, j] -= row[j] / total;
        }

        return QrDecomposition<T>.Factor(system).Solve(target);
    }

    private static T Sum<T>(ReadOnlySpan<T> row) where T : IFloatingPointIeee754<T>
    {
        var sum = T.Zero;
        
        foreach (var value in row)
            sum += value;

        return sum;
    }
}
