using System.Runtime.InteropServices;
using MathForge.Intervals;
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
        ArgumentNullException.ThrowIfNull(objective);
        
        var a = bound.Start;
        var b = bound.End;

        MathGuard.ThrowIfLessThan(b, a, nameof(bound));
        
        MathGuard.ThrowIfNotFinite(b - a, nameof(bound));
        MathGuard.ThrowIfNotFinite(tolerance);

        MathGuard.ThrowIfNegativeOrZero(tolerance);
        MathGuard.ThrowIfNegativeOrZero(maxIterations);

        var left = Evaluate(a);
       
        if (a == b)
            return new OptimizationResult<double>(a, left, 0, Converged: true);

        var right = Evaluate(b);
        var ratio = 1 - Maths<double>.InverseGoldenRatio;
       
        var x = Sample(double.Lerp(a, b, ratio));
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
           
            if (Math.Abs(x.Point - middle) + (b - a) / 2 <= 2 * epsilon)
            {
                converged = true;
                break;
            }

            step = ChooseStep(x, w, v, a, b, epsilon, step, ref previous);
            
            var u = Sample(Math.Clamp(x.Point + step, a, b));
           
            UpdateBracket(u, ref a, ref b, ref x, ref w, ref v);
           
            iteration++;
        }

        if (left < x.Value)
            x = new Observation(bound.Start, left);
        
        if (right < x.Value)
            x = new Observation(bound.End, right);

        return new OptimizationResult<double>(x.Point, x.Value, iteration, converged);

        double Evaluate(double point)
        {
            var value = objective(point);
            
            MathGuard.ThrowIfNotFinite(value);
            
            return value;
        }

        Observation Sample(double point) => new(point, Evaluate(point));
    }

    [StructLayout(LayoutKind.Auto)]
    private readonly record struct Observation(double Point, double Value);

    private static double ChooseStep(Observation x, Observation w, Observation v, double a, double b, double epsilon, double lastStep, ref double previous)
    {
        var middle = double.Lerp(a, b, 0.5);
        var r = (x.Point - w.Point) * (x.Value - v.Value);
        var q = (x.Point - v.Point) * (x.Value - w.Value);
        var step = ((x.Point - v.Point) * q - (x.Point - w.Point) * r) / (2 * (r - q));

        if (Math.Abs(step) < Math.Abs(previous / 2) && x.Point + step > a && x.Point + step < b)
        {
            previous = lastStep;
            
            if (x.Point + step - a < 2 * epsilon || b - x.Point - step < 2 * epsilon)
                step = Math.CopySign(epsilon, middle - x.Point);
        }
        else
        {
            previous = (x.Point < middle ? b : a) - x.Point;
            step = (1 - Maths<double>.InverseGoldenRatio) * previous;
        }

        return Math.CopySign(Math.Max(epsilon, Math.Abs(step)), step);
    }

    private static void UpdateBracket(Observation u, ref double a, ref double b, ref Observation x, ref Observation w, ref Observation v)
    {
        if (u.Value <= x.Value)
        {
            if (u.Point < x.Point)
                b = x.Point;
            else
                a = x.Point;

            (v, w, x) = (w, x, u);
            
            return;
        }

        if (u.Point < x.Point)
            a = u.Point;
        else
            b = u.Point;

        if (u.Value <= w.Value || w == x)
            (v, w) = (w, u);
        else if (u.Value <= v.Value || v == x || v == w)
            v = u;
    }
}
