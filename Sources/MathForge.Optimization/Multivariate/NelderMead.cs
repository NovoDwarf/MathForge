using MathForge.Numerics;
using MathForge.Numerics.Comparers;
using MathForge.Numerics.Exceptions;
using MathForge.Optimization.Results;

namespace MathForge.Optimization.Multivariate;

/// <summary>
/// Derivative-free simplex minimization.
/// </summary>
public static class NelderMead
{
    /// <summary>
    /// Stops when both coordinate spread and objective spread are within absolute tolerance.
    /// </summary>
    public static MultivariateResult Minimize(Func<ReadOnlySpan<double>, double> objective, ReadOnlySpan<double> initial, double step = 1, double tolerance = 1e-8, int maxIterations = 1000)
    {
        MultivariateSearch.Validate(objective, initial, tolerance, maxIterations);

        var n = initial.Length;
        var points = new double[n + 1][];
        var values = new double[n + 1];

        Initialize(objective, initial, step, points, values);

        var center = new double[n];
        var reflected = new double[n];
        var trial = new double[n];

        for (var iteration = 0; ; iteration++)
        {
            Array.Sort(values, points);
           
            var converged = HasConverged(points, values, tolerance);
           
            if (converged || iteration == maxIterations)
                return new MultivariateResult(points[0], values[0], iteration, converged);

            ComputeCentroid(points, center);
            var reflection = Probe(objective, center, points[n], 1, reflected);

            if (NumericUtils.LessThan(reflection, values[n - 1], 0d))
            {
                if (NumericUtils.LessThan(reflection, values[0], 0d))
                {
                    var expansion = Probe(objective, center, points[n], 2, trial);

                    if (NumericUtils.LessThan(expansion, reflection, 0d))
                    {
                        values[n] = expansion;
                        (points[n], trial) = (trial, points[n]);
                        continue;
                    }
                }

                values[n] = reflection;
                (points[n], reflected) = (reflected, points[n]);

                continue;
            }

            var outside = NumericUtils.LessThan(reflection, values[n], 0d);
            var contraction = Probe(objective, center, points[n], outside ? 0.5 : -0.5, trial);

            var accept = outside
                ? NumericUtils.LessThanOrEqual(contraction, reflection, 0d)
                : NumericUtils.LessThan(contraction, values[n], 0d);
           
            if (accept)
            {
                values[n] = contraction;
                (points[n], trial) = (trial, points[n]);

                continue;
            }

            for (var i = 1; i <= n; i++)
                values[i] = Probe(objective, points[0], points[i], -0.5, points[i]);
        }
    }

    private static bool HasConverged(double[][] points, ReadOnlySpan<double> sortedValues, double tolerance)
    {
        if (!FloatingPointComparer.NearlyEquals(sortedValues[^1], sortedValues[0], tolerance, 0d))
            return false;

        var best = points[0];
      
        for (var i = 1; i < points.Length; i++)
        for (var j = 0; j < best.Length; j++)
        {
            if (!FloatingPointComparer.NearlyEquals(points[i][j], best[j], tolerance, 0d))
                return false;
        }

        return true;
    }

    private static void ComputeCentroid(double[][] points, Span<double> center)
    {
        // Reflection uses all vertices except the worst one, sorted last.
        var count = points.Length - 1;
       
        center.Clear();
        
        for (var i = 0; i < count; i++)
        {
            for (var j = 0; j < center.Length; j++)
                center[j] += points[i][j] / count;
        }
    }

    private static void Initialize(Func<ReadOnlySpan<double>, double> objective, ReadOnlySpan<double> initial, double step, double[][] points, double[] values)
    {
        MathGuard.ThrowIfNotPositiveFinite(step);

        var n = initial.Length;

        for (var i = 0; i <= n; i++)
        {
            points[i] = initial.ToArray();

            if (i < n)
            {
                points[i][i] += step;
                MathGuard.ThrowIfEquals(points[i][i], initial[i], nameof(step));
            }

            values[i] = MultivariateSearch.Evaluate(objective, points[i]);
        }
    }

    private static double Probe(Func<ReadOnlySpan<double>, double> objective, double[] center, double[] vertex, double factor, double[] target)
    {
        for (var i = 0; i < center.Length; i++)
            target[i] = center[i] + factor * (center[i] - vertex[i]);

        return MultivariateSearch.Evaluate(objective, target);
    }
}
