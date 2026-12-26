using MathForge.LinearAlgebra.Matrices;
using MathForge.Numerics;
using MathForge.Numerics.Comparers;
using MathForge.Numerics.Exceptions;
using MathForge.Optimization.Results;

namespace MathForge.Optimization.Multivariate;

/// <summary>
/// Unconstrained minimization with analytic gradients and Armijo backtracking.
/// </summary>
public static class GradientSearch
{
    private enum Method { Steepest, Bfgs, Limited, Conjugate }
    
    private sealed class History(int dimension, int capacity)
    {
        private readonly double[] _steps = new double[checked(capacity * dimension)];
        private readonly double[] _changes = new double[checked(capacity * dimension)];
        private readonly double[] _curvature = new double[capacity];
        private readonly double[] _alpha = new double[capacity];

        private int _count;
        private int _next;
        private double _scale = 1;

        private Span<double> Step(int i) 
            => _steps.AsSpan(i * dimension, dimension);
        
        private Span<double> Change(int i)
            => _changes.AsSpan(i * dimension, dimension);

        public void Add(ReadOnlySpan<double> step, ReadOnlySpan<double> change)
        {
            var curvature = Dot(step, change);
            var scale = curvature / Dot(change, change);
          
            if (!double.IsFinite(scale) || NumericUtils.LessThanOrEqual(scale, 0d, 0d))
                return;

            _scale = scale;
            _curvature[_next] = curvature;
           
            step.CopyTo(Step(_next));
            change.CopyTo(Change(_next));
           
            _next = (_next + 1) % capacity;
            _count = Math.Min(capacity, _count + 1);
        }

        public void Apply(Span<double> direction)
        {
            var index = _next;
            
            for (var i = 0; i < _count; i++)
            {
                index = index == 0 ? capacity - 1 : index - 1;
                _alpha[index] = Dot(Step(index), direction) / _curvature[index];
                
                var change = Change(index);
                
                for (var j = 0; j < dimension; j++)
                    direction[j] -= _alpha[index] * change[j];
            }

            for (var j = 0; j < dimension; j++)
                direction[j] *= _scale;

            for (var i = 0; i < _count; i++)
            {
                var beta = Dot(Change(index), direction) / _curvature[index];
                var step = Step(index);
               
                for (var j = 0; j < dimension; j++)
                    direction[j] += (_alpha[index] - beta) * step[j];

                index = (index + 1) % capacity;
            }
        }
    }
    
    /// <summary>
    /// Steepest descent. The gradient callback must write every component.
    /// </summary>
    public static MultivariateResult GradientDescent(Func<ReadOnlySpan<double>, double> objective, Action<ReadOnlySpan<double>, Span<double>> gradient, ReadOnlySpan<double> initial, double tolerance = 1e-8, int maxIterations = 1000)
        => Minimize(objective, gradient, initial, tolerance, maxIterations, Method.Steepest);

    /// <summary>
    /// Full inverse-Hessian BFGS. The gradient callback must write every component.
    /// </summary>
    public static MultivariateResult Bfgs(Func<ReadOnlySpan<double>, double> objective, Action<ReadOnlySpan<double>, Span<double>> gradient, ReadOnlySpan<double> initial, double tolerance = 1e-8, int maxIterations = 1000)
        => Minimize(objective, gradient, initial, tolerance, maxIterations, Method.Bfgs);

    /// <summary>Limited-memory BFGS storing at most memory correction pairs.</summary>
    public static MultivariateResult Lbfgs(Func<ReadOnlySpan<double>, double> objective, Action<ReadOnlySpan<double>, Span<double>> gradient, ReadOnlySpan<double> initial, double tolerance = 1e-8, int maxIterations = 1000, int memory = 10)
    {
        MathGuard.ThrowIfNegativeOrZero(memory);
        return Minimize(objective, gradient, initial, tolerance, maxIterations, Method.Limited, Math.Min(memory, maxIterations));
    }

    /// <summary>
    /// Nonlinear PolakвЂ“RibiГЁre+ search with restart on loss of descent.
    /// </summary>
    public static MultivariateResult ConjugateGradient(Func<ReadOnlySpan<double>, double> objective, Action<ReadOnlySpan<double>, Span<double>> gradient, ReadOnlySpan<double> initial, double tolerance = 1e-8, int maxIterations = 1000)
        => Minimize(objective, gradient, initial, tolerance, maxIterations, Method.Conjugate);


    private static MultivariateResult Minimize(Func<ReadOnlySpan<double>, double> objective, Action<ReadOnlySpan<double>, Span<double>> gradient, ReadOnlySpan<double> initial, double tolerance, int maxIterations, Method method, int memory = 0)
    {
        MultivariateSearch.Validate(objective, initial, tolerance, maxIterations);
        MathGuard.ThrowIfNull(gradient);
        
        var n = initial.Length;
        var point = initial.ToArray();
        var trial = new double[n];
        var g = new double[n];
        var next = new double[n];
        var direction = new double[n];
        var history = method == Method.Limited ? new History(n, memory) : null;
        var inverse = method == Method.Bfgs ? Matrix<double>.Identity(n) : null;
        var value = MultivariateSearch.Evaluate(objective, point);
       
        gradient(point, g);
      
        for (var iteration = 0; ; iteration++)
        {
            var norm = PrepareDirection(g, direction, inverse, iteration > 0 && method == Method.Conjugate);
           
            var converged = FloatingPointComparer.IsNearlyZero(norm, tolerance);
            if (converged || iteration == maxIterations)
                return new MultivariateResult(point, value, iteration, converged);

            history?.Apply(direction);
            var slope = Dot(g, direction);
            
            if (!double.IsFinite(slope) || NumericUtils.GreaterThanOrEqual(slope, 0d, 0d))
                return new MultivariateResult(point, value, iteration, Converged: false);

            var candidate = Backtrack(objective, point, direction, slope, value, trial);
           
            if (NumericUtils.GreaterThanOrEqual(candidate, value, 0d))
                return new MultivariateResult(point, value, iteration, Converged: false);

            gradient(trial, next);
         
            if (method == Method.Conjugate)
            {
                ConjugateDirection(g, next, direction);
            }
            else if (inverse is not null || history is not null)
            {
                for (var i = 0; i < n; i++)
                {
                    direction[i] = trial[i] - point[i];
                    g[i] = next[i] - g[i];
                }

                if (inverse is not null)
                    Update(inverse, direction, g, point);
                else
                    history!.Add(direction, g);
            }

            (point, trial) = (trial, point);
            (g, next) = (next, g);
           
            value = candidate;
        }
    }

    private static double PrepareDirection(double[] gradient, double[] direction, Matrix<double>? inverse, bool keepConjugateDirection)
    {
        MathGuard.ThrowIfAnyNotFinite(gradient);

        var norm = 0.0;
      
        for (var i = 0; i < gradient.Length; i++)
        {
            norm = Math.Max(norm, Math.Abs(gradient[i]));
           
            if (!keepConjugateDirection)
                direction[i] = inverse is null ? -gradient[i] : -Dot(inverse.GetRowSpan(i), gradient);
        }

        return norm;
    }

    private static void ConjugateDirection(double[] current, double[] next, double[] direction)
    {
        var numerator = 0.0;

        for (var i = 0; i < next.Length; i++)
            numerator += next[i] * (next[i] - current[i]);

        var beta = Math.Max(0, numerator / Dot(current, current));
        for (var i = 0; i < next.Length; i++)
            direction[i] = beta * direction[i] - next[i];

        if (!NumericUtils.GreaterThanOrEqual(Dot(direction, next), 0d, 0d))
            return;

        for (var i = 0; i < next.Length; i++)
            direction[i] = -next[i];
    }

    private static double Backtrack(Func<ReadOnlySpan<double>, double> objective, double[] point,
        double[] direction, double slope, double value, double[] trial)
    {
        for (var step = 1.0; NumericUtils.GreaterThan(step, 0d, 0d); step *= 0.5)
        {
            for (var i = 0; i < point.Length; i++)
                trial[i] = point[i] + step * direction[i];

            if (trial.AsSpan().SequenceEqual(point))
                break;
           
            if (!MultivariateSearch.IsFinite(trial))
                continue;

            var candidate = objective(trial);
          
            if (double.IsFinite(candidate) && NumericUtils.LessThan(candidate, value, 0d) && NumericUtils.LessThanOrEqual(candidate, value + 1e-4 * step * slope, 0d))
                return candidate;
        }

        return value;
    }

    private static void Update(Matrix<double> inverse, double[] s, double[] y, double[] work)
    {
        var curvature = Dot(s, y);

        if (!double.IsFinite(curvature) || NumericUtils.LessThanOrEqual(curvature, 0d, 0d))
            return;

        for (var i = 0; i < y.Length; i++)
            work[i] = Dot(inverse.GetRowSpan(i), y);

        var scale = 1 + Dot(y, work) / curvature;

        for (var i = 0; i < y.Length; i++)
        for (var j = 0; j <= i; j++)
        {
            var change = (scale * s[i] * s[j] - s[i] * work[j] - work[i] * s[j]) / curvature;
            inverse[j, i] = inverse[i, j] + change;
            inverse[i, j] = inverse[j, i];
        }
    }

    private static double Dot(ReadOnlySpan<double> x, ReadOnlySpan<double> y)
    {
        var sum = 0.0;
       
        for (var i = 0; i < x.Length; i++)
            sum = Math.FusedMultiplyAdd(x[i], y[i], sum);

        return sum;
    }
}
