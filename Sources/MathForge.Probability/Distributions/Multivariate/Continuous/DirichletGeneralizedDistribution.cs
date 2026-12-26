using System.Numerics;
using MathForge.Abstractions;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Distributions.Univariate.Continuous.Beta;
using MathForge.Numerical.SpecialFunctions.Beta;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Multivariate.Continuous;

/// <summary>
/// Generalized Dirichlet law defined by independent beta stick-breaking fractions and the remaining simplex component.
/// </summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Multivariate", "Continuous")]
public sealed class DirichletGeneralizedDistribution<T> : IDistribution<T[]>, ISupport<T[]>
    where T : IFloatingPointIeee754<T>
{
    private readonly BetaFunctions<T>[] _fractions;

    /// <summary>
    /// Creates a uniform two-component simplex law.
    /// </summary>
    public DirichletGeneralizedDistribution() : this([T.One], [T.One]) { }

    /// <summary>
    /// Creates a law from positive beta shapes, one pair for each stick-breaking fraction.
    /// </summary>
    public DirichletGeneralizedDistribution(T[] alpha, T[] beta)
    {
        MathGuard.ThrowIfNull(alpha);
        MathGuard.ThrowIfNullOrLengthMismatch(beta, alpha.Length);
        MathGuard.ThrowIfEmpty(alpha);

        _fractions = new BetaFunctions<T>[alpha.Length];

        for (var index = 0; index < alpha.Length; index++)
            _fractions[index] = new BetaFunctions<T>(alpha[index], beta[index]);
    }

    /// <summary>Gets the number of simplex components.</summary>
    public int Dimension => _fractions.Length + 1;

    /// <summary>Returns the first set of beta shapes.</summary>
    public T[] Alpha => _fractions.Select(fraction => fraction.Alpha).ToArray();

    /// <summary>Returns the second set of beta shapes.</summary>
    public T[] Beta => _fractions.Select(fraction => fraction.Beta).ToArray();

    /// <summary>Checks membership in the closed unit simplex, allowing floating-point rounding.</summary>
    public bool Contains(T[] value)
        => value is not null && value.Length == Dimension
           && value.All(x => x >= T.Zero && x <= T.One)
           && T.Abs(value.Aggregate(T.Zero, (sum, x) => sum + x) - T.One) <= T.Max(T.CreateSaturating(1e-12), Numbers<T>.Four * (T.BitIncrement(T.One) - T.One));

    /// <summary>Gets the covariance matrix computed from the independent beta fractions.</summary>
    public T[,] Covariance
    {
        get
        {
            var mean = Mean;
            var result = new T[Dimension, Dimension];
            var remainingSecondMoment = T.One;
            
            for (var row = 0; row < _fractions.Length; row++)
            {
                var fraction = _fractions[row];
                var p = fraction.Mean;
                var q = fraction.ComplementaryMean;
                var variance = fraction.Moments.Variance;
                var secondMoment = T.FusedMultiplyAdd(p, p, variance);
               
                result[row, row] = T.Max(T.Zero, T.FusedMultiplyAdd(remainingSecondMoment, secondMoment, -mean[row] * mean[row]));
                
                var crossMoment = remainingSecondMoment * p * q * (T.One - fraction.InverseConcentration);
               
                for (var column = row + 1; column < _fractions.Length; column++)
                {
                    var covariance = T.FusedMultiplyAdd(crossMoment, _fractions[column].Mean, -mean[row] * mean[column]);
                    result[row, column] = result[column, row] = covariance;
                    crossMoment *= _fractions[column].ComplementaryMean;
                }
                
                result[row, Dimension - 1] = result[Dimension - 1, row] = crossMoment - mean[row] * mean[^1];
                remainingSecondMoment *= T.FusedMultiplyAdd(q, q, variance);
            }
            
            result[Dimension - 1, Dimension - 1] = T.Max(T.Zero, remainingSecondMoment - mean[^1] * mean[^1]);
            return result;
        }
    }

    /// <summary>Gets the expected simplex coordinates, including the final remaining fraction.</summary>
    public T[] Mean
    {
        get
        {
            var result = new T[_fractions.Length + 1];
            var remaining = T.One;

            for (var index = 0; index < _fractions.Length; index++)
            {
                result[index] = remaining * _fractions[index].Mean;
                remaining *= _fractions[index].ComplementaryMean;
            }

            result[^1] = remaining;
            return result;
        }
    }

    /// <summary>
    /// Evaluates the interior density. Its value at the boundary is defined as zero.
    /// </summary>
    public T ProbabilityDensity(T[] x)
        => T.Exp(LogProbabilityDensity(x));

    /// <summary>
    /// Evaluates the logarithmic density including the stick-breaking Jacobian.
    /// </summary>
    public T LogProbabilityDensity(T[] x)
    {
        MathGuard.ThrowIfNullOrLengthMismatch(x, _fractions.Length + 1);

        if (x.Any(T.IsNaN)) return T.NaN;

        if (x.Any(value => value <= T.Zero || value >= T.One) || !Contains(x))
            return T.NegativeInfinity;

        // Compute suffix sums rather than subtracting nearly equal numbers from one.
        var remaining = x[^1];
        var result = T.Zero;

        for (var index = _fractions.Length - 1; index >= 0; index--)
        {
            var logRest = T.Log(remaining);
           
            remaining += x[index];
            
            var logRemaining = T.Log(remaining);
            var fraction = _fractions[index];
            
            result += (fraction.Alpha - T.One) * (T.Log(x[index]) - logRemaining)
                      + (fraction.Beta - T.One) * (logRest - logRemaining)
                      - LogBetaFunction.Calculate(fraction.Alpha, fraction.Beta) - logRemaining;
        }

        return result;
    }

    /// <inheritdoc />
    public T[] Sample(IRandom random)
    {
        MathGuard.ThrowIfNull(random);

        var result = new T[_fractions.Length + 1];
        var remaining = T.One;

        for (var index = 0; index < _fractions.Length; index++)
        {
            var fraction = BetaSampler<T>.Sample(random, _fractions[index].Alpha, _fractions[index].Beta);
           
            result[index] = remaining * fraction;
            remaining *= T.One - fraction;
        }

        result[^1] = remaining;
        return result;
    }
}
