using System.Runtime.InteropServices;
using MathForge.Intervals;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Optimization.Results;

namespace MathForge.Optimization;

/// <summary>
/// Bounded Brent minimization with safeguarded parabolic interpolation.
/// </summary>
public static class BrentSearch
{
    /// <summary>
    /// Minimizes a finite unimodal objective on a closed interval, including endpoints.
    /// </summary>
    public static OptimizationResult<double> Minimize(Func<double, double> objective, Interval<double> bound, double tolerance = 1e-10, int maxIterations = 256)
    {
        MathGuard.ThrowIfNull(objective);

        var a = bound.Start;
        var b = bound.End;

        MathGuard.ThrowIfLessThan(b, a, nameof(bound));

        MathGuard.ThrowIfNotFinite(b - a, nameof(bound));
        MathGuard.ThrowIfNotPositiveFinite(tolerance);
        MathGuard.ThrowIfNegativeOrZero(maxIterations);

        var left = Sample(objective, a);

        if (NumericUtils.Approximately(a, b, 0d))
            return new OptimizationResult<double>(a, left.Value, 0, Converged: true);

        var right = Sample(objective, b);
        var ratio = 1 - Maths<double>.InverseGoldenRatio;

        var x = Sample(objective, double.Lerp(a, b, ratio));
        var w = x;
        var v = x;

        var step = 0.0;
        var previous = 0.0;
        var iteration = 0;
        var converged = false;

        while (iteration < maxIterations)
        {
            var middle = double.Lerp(a, b, 0.5);
            var epsilon = tolerance + 2 * Floats<double>.MachineEpsilon * Math.Abs(x.Point);

            if (NumericUtils.LessThanOrEqual(Math.Abs(x.Point - middle) + (b - a) / 2, 2 * epsilon, 0d))
            {
                converged = true;
                break;
            }

            step = ChooseStep(x, w, v, a, b, epsilon, step, ref previous);

            var u = Sample(objective, Math.Clamp(x.Point + step, a, b));

            UpdateBracket(u, ref a, ref b, ref x, ref w, ref v);

            iteration++;
        }

        if (NumericUtils.LessThan(left.Value, x.Value, 0d))
            x = left;

        if (NumericUtils.LessThan(right.Value, x.Value, 0d))
            x = right;

        return new OptimizationResult<double>(x.Point, x.Value, iteration, converged);
    }

    private static Observation Sample(Func<double, double> objective, double point)
    {
        var value = objective(point);
        MathGuard.ThrowIfNotFinite(value);
        return new Observation(point, value);
    }

    [StructLayout(LayoutKind.Auto)]
    private readonly record struct Observation(double Point, double Value);

    private static double ChooseStep(Observation x, Observation w, Observation v, double a, double b, double epsilon, double lastStep, ref double previous)
    {
        var middle = double.Lerp(a, b, 0.5);
        var r = (x.Point - w.Point) * (x.Value - v.Value);
        var q = (x.Point - v.Point) * (x.Value - w.Value);
        var step = ((x.Point - v.Point) * q - (x.Point - w.Point) * r) / (2 * (r - q));

        var candidate = x.Point + step;
        if (NumericUtils.LessThan(Math.Abs(step), Math.Abs(previous / 2), 0d) &&
            NumericUtils.GreaterThan(candidate, a, 0d) && NumericUtils.LessThan(candidate, b, 0d))
        {
            previous = lastStep;

            if (NumericUtils.LessThan(candidate - a, 2 * epsilon, 0d) ||
                NumericUtils.LessThan(b - x.Point - step, 2 * epsilon, 0d))
                step = Math.CopySign(epsilon, middle - x.Point);
        }
        else
        {
            previous = (NumericUtils.LessThan(x.Point, middle, 0d) ? b : a) - x.Point;
            step = (1 - Maths<double>.InverseGoldenRatio) * previous;
        }

        return Math.CopySign(Math.Max(epsilon, Math.Abs(step)), step);
    }

    private static void UpdateBracket(Observation u, ref double a, ref double b, ref Observation x, ref Observation w, ref Observation v)
    {
        if (NumericUtils.LessThanOrEqual(u.Value, x.Value, 0d))
        {
            if (NumericUtils.LessThan(u.Point, x.Point, 0d))
                b = x.Point;
            else
                a = x.Point;

            (v, w, x) = (w, x, u);

            return;
        }

        if (NumericUtils.LessThan(u.Point, x.Point, 0d))
            a = u.Point;
        else
            b = u.Point;

        if (NumericUtils.LessThanOrEqual(u.Value, w.Value, 0d) || w == x)
            (v, w) = (w, u);
        else if (NumericUtils.LessThanOrEqual(u.Value, v.Value, 0d) || v == x || v == w)
            v = u;
    }
}
