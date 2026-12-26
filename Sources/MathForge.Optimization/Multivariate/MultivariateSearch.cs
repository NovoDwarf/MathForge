using System.Runtime.CompilerServices;
using MathForge.Numerics.Exceptions;

namespace MathForge.Optimization.Multivariate;

internal static class MultivariateSearch
{
    internal static void Validate(Func<ReadOnlySpan<double>, double> objective, ReadOnlySpan<double> initial, double tolerance, int maxIterations, [CallerArgumentExpression(nameof(initial))] string? paramName = null)
    {
        MathGuard.ThrowIfNull(objective);
        ValidatePoint(initial, tolerance, maxIterations, paramName);
    }

    internal static void ValidatePoint(ReadOnlySpan<double> initial, double tolerance, int maxIterations, [CallerArgumentExpression(nameof(initial))] string? paramName = null)
    {
        MathGuard.ThrowIfEmpty(initial, paramName, "Expected a nonempty finite point.");
        MathGuard.ThrowIfAnyNotFinite(initial, paramName);
        MathGuard.ThrowIfNotPositiveFinite(tolerance);
        MathGuard.ThrowIfNegativeOrZero(maxIterations);
    }

    // A nonfinite trial can be retried with a smaller step before calling user code.
    internal static bool IsFinite(ReadOnlySpan<double> trial)
    {
        foreach (var coordinate in trial)
        {
            if (!double.IsFinite(coordinate))
                return false;
        }

        return true;
    }

    internal static double Evaluate(Func<ReadOnlySpan<double>, double> objective, ReadOnlySpan<double> point)
    {
        MathGuard.ThrowIfAnyNotFinite(point);
       
        var value = objective(point);
       
        MathGuard.ThrowIfNotFinite(value);
        return value;
    }
}
