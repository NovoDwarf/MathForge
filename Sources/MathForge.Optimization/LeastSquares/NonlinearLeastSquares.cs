using MathForge.LinearAlgebra.Matrices;
using MathForge.Numerics;
using MathForge.Numerics.Comparers;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Optimization.Multivariate;
using MathForge.Optimization.Results;

namespace MathForge.Optimization.LeastSquares;

/// <summary>
/// Minimizes half the sum of squared residuals using a row-major analytic Jacobian.
/// </summary>
public static class NonlinearLeastSquares
{
    /// <summary>
    /// Gauss-Newton with backtracking. The Jacobian must have full column rank.
    /// </summary>
    public static MultivariateResult GaussNewton(Action<ReadOnlySpan<double>, Span<double>> residuals, Action<ReadOnlySpan<double>, Span<double>> jacobian, ReadOnlySpan<double> initial, int residualCount, double tolerance = 1e-8, int maxIterations = 200)
        => Fit(residuals, jacobian, initial, residualCount, tolerance, maxIterations, 0);
    
    /// <summary>Fits a model by minimizing half the squared residual norm with adaptive damping and augmented QR solves.</summary>
    /// <param name="residuals">Callback that fills every residual at the supplied point.</param>
    /// <param name="jacobian">Callback that writes the residual derivatives in row-major order.</param>
    /// <param name="initial">Initial parameter values. The solver works on a copy.</param>
    /// <param name="residualCount">Number of residuals written by each evaluation.</param>
    /// <param name="tolerance">Stopping threshold for the infinity norm of the gradient.</param>
    /// <param name="maxIterations">Maximum iteration budget.</param>
    /// <param name="damping">Positive initial damping coefficient.</param>
    /// <returns>The fitted point, half the squared residual norm, iteration count and convergence flag.</returns>
    /// <exception cref="System.ArithmeticException">The initial residual norm or a Jacobian entry is nonfinite.</exception>
    public static MultivariateResult LevenbergMarquardt(Action<ReadOnlySpan<double>, Span<double>> residuals, Action<ReadOnlySpan<double>, Span<double>> jacobian, ReadOnlySpan<double> initial, int residualCount, double tolerance = 1e-8, int maxIterations = 200, double damping = 0.001)
    {
        MathGuard.ThrowIfNotPositiveFinite(damping);

        return Fit(residuals, jacobian, initial, residualCount, tolerance, maxIterations, damping);
    }

    private static MultivariateResult Fit(Action<ReadOnlySpan<double>, Span<double>> residuals, Action<ReadOnlySpan<double>, Span<double>> jacobian, ReadOnlySpan<double> initial, int residualCount, double tolerance, int maxIterations, double damping)
    {
        MathGuard.ThrowIfNull(residuals);
        MathGuard.ThrowIfNull(jacobian);
        MultivariateSearch.ValidatePoint(initial, tolerance, maxIterations);
        MathGuard.ThrowIfNegativeOrZero(residualCount);

        var n = initial.Length;
        var damped = NumericUtils.GreaterThan(damping, 0d, 0d);
        var rows = damped ? checked(residualCount + n) : residualCount;
       
        var system = new Matrix<double>(rows, n);
       
        var point = initial.ToArray();
       
        var trial = new double[n];
        var errors = new double[rows];
        var candidate = new double[rows];
        
        var value = Evaluate(residuals, point, errors.AsSpan(0, residualCount));

        MathGuard.ThrowIfNotFinite(value, MathGuardExceptionKind.Arithmetic, nameof(value), "Nonfinite initial residual norm.");

        var entries = system.AsSpan()[..(residualCount * n)];
        for (var iteration = 0; ; iteration++)
        {
            jacobian(point, entries);
            MathGuard.ThrowIfAnyNotFinite(entries, MathGuardExceptionKind.Arithmetic, nameof(jacobian), "Nonfinite Jacobian.");

            var norm = GradientNorm(system, errors, residualCount);

            var converged = FloatingPointComparer.IsNearlyZero(norm, tolerance);
            if (converged || iteration == maxIterations)
                return new MultivariateResult(point, value, iteration, converged);

            if (damped)
            {
                var diagonal = Math.Sqrt(damping);
                for (var i = 0; i < n; i++)
                    system[residualCount + i, i] = diagonal;
            }

            var correction = LinearLeastSquares.Solve(system, errors);
            var loss = TryStep(residuals, point, correction, trial, candidate.AsSpan(0, residualCount), value, backtrack: !damped);

            if (NumericUtils.GreaterThanOrEqual(loss, value, 0d))
            {
                var increasedDamping = damping * 10;
                if (!damped || !double.IsFinite(increasedDamping))
                    return new MultivariateResult(point, value, iteration, false);

                damping = increasedDamping;
                continue;
            }

            if (damped)
                damping = Math.Max(Floats<double>.MinPositive, damping / 3);

            (point, trial) = (trial, point);
            (errors, candidate) = (candidate, errors);

            value = loss;
        }
    }

    private static double GradientNorm(Matrix<double> jacobian, double[] errors, int count)
    {
        var norm = 0.0;

        for (var j = 0; j < jacobian.Columns; j++)
        {
            var component = 0.0;

            for (var i = 0; i < count; i++)
                component = Math.FusedMultiplyAdd(jacobian[i, j], errors[i], component);

            norm = Math.Max(norm, Math.Abs(component));
        }

        return norm;
    }

    private static double TryStep(Action<ReadOnlySpan<double>, Span<double>> residuals, double[] point, double[] correction, double[] trial, Span<double> errors, double value, bool backtrack)
    {
        for (var scale = 1.0; NumericUtils.GreaterThan(scale, 0d, 0d); scale *= 0.5)
        {
            for (var i = 0; i < point.Length; i++)
                trial[i] = point[i] - scale * correction[i];

            if (trial.AsSpan().SequenceEqual(point))
                break;

            if (MultivariateSearch.IsFinite(trial))
            {
                var loss = Evaluate(residuals, trial, errors);

                if (NumericUtils.LessThan(loss, value, 0d))
                    return loss;
            }

            if (!backtrack)
                break;
        }

        return value;
    }

    private static double Evaluate(Action<ReadOnlySpan<double>, Span<double>> residuals, double[] point, Span<double> errors)
    {
        residuals(point, errors);
        var sum = 0.0;

        foreach (var error in errors)
            sum = Math.FusedMultiplyAdd(error, error, sum);

        return 0.5 * sum;
    }
}
