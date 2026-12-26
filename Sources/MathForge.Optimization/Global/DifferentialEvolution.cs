using MathForge.Numerics;
using MathForge.Numerics.Comparers;
using MathForge.Numerics.Exceptions;
using MathForge.Optimization.Multivariate;
using MathForge.Optimization.Results;
using MathForge.Random.Abstractions;

namespace MathForge.Optimization.Global;

/// <summary>
/// Box-constrained DE/rand/1/bin with immediate replacement.
/// </summary>
public static class DifferentialEvolution
{
    /// <summary>
    /// Minimizes a finite objective. Convergence indicates absolute population objective spread.
    /// </summary>
    public static MultivariateResult Minimize(Func<ReadOnlySpan<double>, double> objective, ReadOnlySpan<double> lower, ReadOnlySpan<double> upper, IRandom random, int populationSize = 40, int maxIterations = 1000, double tolerance = 1e-10)
    {
        MathGuard.ThrowIfNull(random);
        MultivariateSearch.Validate(objective, lower, tolerance, maxIterations);
        
        MathGuard.ThrowIfLessThan(populationSize, 4);
        MathGuard.ThrowIfLengthMismatch(upper, lower.Length, MathGuardExceptionKind.Argument, nameof(upper), "Expected matching bounds.");

        for (var j = 0; j < upper.Length; j++)
        {
            MathGuard.ThrowIfLessThan(upper[j], lower[j], nameof(upper));
            MathGuard.ThrowIfNotFinite(upper[j] - lower[j], nameof(upper));
        }

        var population = new double[populationSize][];
        var values = new double[populationSize];
        
        for (var i = 0; i < populationSize; i++)
        {
            var point = new double[lower.Length];
            
            for (var j = 0; j < point.Length; j++)
                point[j] = double.Lerp(lower[j], upper[j], random.NextDouble());

            population[i] = point;
            values[i] = MultivariateSearch.Evaluate(objective, point);
        }

        var trial = new double[lower.Length];
       
        for (var iteration = 0; ; iteration++)
        {
            var best = Array.IndexOf(values, values.Min());
            var converged = FloatingPointComparer.NearlyEquals(values.Max(), values[best], tolerance, 0d);
           
            if (converged || iteration == maxIterations)
                return new MultivariateResult(population[best], values[best], iteration, converged);

            for (var i = 0; i < populationSize; i++)
            {
                Mutate(population, i, lower, upper, random, trial);
                var value = MultivariateSearch.Evaluate(objective, trial);

                if (NumericUtils.GreaterThan(value, values[i], 0d))
                    continue;
                
                (population[i], trial) = (trial, population[i]);
                values[i] = value;
            }
        }
    }

    private static void Mutate(double[][] population, int target, ReadOnlySpan<double> lower, ReadOnlySpan<double> upper, IRandom random, Span<double> trial)
    {
        Span<int> excluded = stackalloc int[3];
        
        excluded[0] = target;
        var a = Draw(population, random, excluded[..1]);
        
        excluded[1] = a;
        var b = Draw(population, random, excluded[..2]);
        
        excluded[2] = b;
        var c = Draw(population, random, excluded);
        
        var forced = random.Next(trial.Length);
       
        for (var j = 0; j < trial.Length; j++)
        {
            var mutant = population[a][j] + 0.8 * (population[b][j] - population[c][j]);
           
            trial[j] = j == forced || NumericUtils.LessThan(random.NextDouble(), 0.9, 0d)
                ? Math.Clamp(mutant, lower[j], upper[j])
                : population[target][j];
        }
    }

    private static int Draw(double[][] population, IRandom random, Span<int> excluded)
    {
        excluded.Sort();
       
        var index = random.Next(population.Length - excluded.Length);
       
        foreach (var skip in excluded)
        {
            if (index >= skip)
                index++;
        }

        return index;
    }
}
