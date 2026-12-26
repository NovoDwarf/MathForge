using System.Numerics;
using MathForge.Abstractions;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Multivariate.Continuous;

/// <summary>
/// Dirichlet distribution with positive concentrations on the unit simplex.
/// </summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Multivariate", "Continuous")]
public sealed class DirichletDistribution<T> : IDistribution<T[]>, ISupport<T[]>
    where T : IFloatingPointIeee754<T>
{
    private readonly T[] _concentrations;
    private readonly T _total;
    private readonly T _logNormalizer;

    /// <summary>
    /// Creates the uniform distribution on the two-component simplex.
    /// </summary>
    public DirichletDistribution() : this([T.One, T.One]) { }

    /// <summary>
    /// Creates a Dirichlet law with one positive finite concentration per component.
    /// </summary>
    public DirichletDistribution(T[] concentrations)
    {
        MathGuard.ThrowIfNull(concentrations);
        MathGuard.ThrowIfLessThan(concentrations.Length, 2, nameof(concentrations));
        MathGuard.ThrowIfAnyNotPositiveFinite(concentrations);

        _concentrations = (T[])concentrations.Clone();
        _total = _concentrations.Aggregate(T.Zero, (sum, value) => sum + value);

        MathGuard.ThrowIfNotFinite(_total, nameof(concentrations));

        _logNormalizer = LogGammaFunction.Calculate(_total) - _concentrations.Aggregate(T.Zero, (sum, value) => sum + LogGammaFunction.Calculate(value));

        MathGuard.ThrowIfNotFinite(_logNormalizer, MathGuardExceptionKind.Arithmetic, nameof(_logNormalizer), "The normalization constant exceeds the numeric range.");
    }

    private static T Tolerance => T.Max(T.CreateSaturating(1e-12), Numbers<T>.Four * (T.BitIncrement(T.One) - T.One));

    /// <summary>Gets the number of simplex components.</summary>
    public int Dimension => _concentrations.Length;

    /// <summary>Checks membership in the closed unit simplex, allowing floating-point rounding.</summary>
    public bool Contains(T[] value)
        => value is not null && value.Length == Dimension
           && value.All(x => x >= T.Zero && x <= T.One)
           && T.Abs(value.Aggregate(T.Zero, (sum, x) => sum + x) - T.One) <= Tolerance;

    /// <summary>Gets the unique interior mode when every concentration exceeds one; otherwise null.</summary>
    public T[]? InteriorMode => _concentrations.All(x => x > T.One)
        ? _concentrations.Select(x => (x - T.One) / (_total - T.CreateChecked(Dimension))).ToArray()
        : null;

    /// <summary>Returns a copy of the concentration parameters.</summary>
    public T[] Concentrations => (T[])_concentrations.Clone();

    /// <summary>Gets the expected simplex coordinates.</summary>
    public T[] Mean => _concentrations.Select(value => value / _total).ToArray();

    /// <summary>Gets the covariance matrix of the simplex coordinates.</summary>
    public T[,] Covariance
    {
        get
        {
            var mean = Mean;
            var result = new T[mean.Length, mean.Length];

            for (var row = 0; row < mean.Length; row++)
            for (var column = 0; column < mean.Length; column++)
                result[row, column] = mean[row] * ((row == column ? T.One : T.Zero) - mean[column]) / (_total + T.One);

            return result;
        }
    }

    /// <summary>
    /// Evaluates the density in the interior, with density defined as zero at the boundary.
    /// </summary>
    public T ProbabilityDensity(T[] x) 
        => T.Exp(LogProbabilityDensity(x));

    /// <summary>
    /// Evaluates the natural logarithm of the density.
    /// </summary>
    public T LogProbabilityDensity(T[] x)
    {
        MathGuard.ThrowIfNullOrLengthMismatch(x, _concentrations.Length);

        if (x.Any(T.IsNaN))
            return T.NaN;
       
        var sum = T.Zero;
        var result = _logNormalizer;

        for (var index = 0; index < x.Length; index++)
        {
            if (x[index] <= T.Zero || x[index] >= T.One)
                return T.NegativeInfinity;

            sum += x[index];
            result += (_concentrations[index] - T.One) * T.Log(x[index]);
        }
        
        return T.Abs(sum - T.One) <= Tolerance ? result : T.NegativeInfinity;
    }

    /// <inheritdoc />
    public T[] Sample(IRandom random)
    {
        MathGuard.ThrowIfNull(random);

        var logs = new T[_concentrations.Length];

        for (var index = 0; index < logs.Length; index++)
            logs[index] = GammaSampler<T>.SampleLog(random, _concentrations[index]);

        var maximum = logs.Max();

        MathGuard.ThrowIfNotFinite(maximum, MathGuardExceptionKind.Arithmetic, nameof(maximum), "Sample exceeded the representable logarithmic range.");

        var total = T.Zero;

        for (var index = 0; index < logs.Length; index++)
        {
            logs[index] = T.Exp(logs[index] - maximum);
            total += logs[index];
        }

        for (var index = 0; index < logs.Length; index++)
            logs[index] /= total;

        return logs;
    }
}
