using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.LinearAlgebra.Matrices;
using MathForge.Numerical.LinearAlgebra.Decompositions;

namespace MathForge.Optimization.LeastSquares;

/// <summary>
/// Fits full-column-rank linear models. Include a column of ones for an intercept.
/// </summary>
public static class LinearLeastSquares
{
    /// <summary>
    /// Returns coefficients minimizing the sum of squared residuals.
    /// </summary>
    public static T[] Solve<T>(Matrix<T> design, ReadOnlySpan<T> observations) where T : IFloatingPointIeee754<T>
        => QrDecomposition<T>.Factor(design).Solve(observations);

    /// <summary>
    /// Minimizes the sum of weighted squared residuals. Zero weights exclude rows.
    /// </summary>
    public static T[] SolveWeighted<T>(Matrix<T> design, ReadOnlySpan<T> observations, ReadOnlySpan<T> weights) where T : IFloatingPointIeee754<T>
    {
        MathGuard.ThrowIfNull(design);
        MathGuard.ThrowIfNotEquals(observations.Length, design.Rows, nameof(observations));
        MathGuard.ThrowIfNotEquals(weights.Length, design.Rows, nameof(weights));

        var scaled = new Matrix<T>(design.Rows, design.Columns);
        var target = new T[design.Rows];

        for (var row = 0; row < design.Rows; row++)
        {
            var weight = weights[row];

            MathGuard.ThrowIfNotNonNegativeFinite(weight, nameof(weights));

            var scale = T.Sqrt(weight);
            target[row] = observations[row] * scale;

            for (var column = 0; column < design.Columns; column++)
                scaled[row, column] = design[row, column] * scale;
        }

        return Solve(scaled, target);
    }
}
