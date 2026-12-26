using System.Numerics;
using MathForge.Abstractions;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling;

namespace MathForge.Distributions.Directional.Spherical;

/// <summary>
/// Antipodally symmetric Bingham distribution on the sphere in three dimensions, with diagonal concentration in the chosen coordinate frame.
/// </summary>
/// <remarks>
/// Sampling is rejection-based and is best suited to moderate concentrations. The unnormalized log density is supplied; a normalized density is not approximated.
/// </remarks>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Spherical", "Multivariate")]
public sealed class BinghamDistribution<T> : IDistribution<T[]>, ISupport<T[]> 
    where T : IFloatingPointIeee754<T>
{
    private readonly T[] _concentrations;

    /// <summary>
    /// Creates the uniform sphere distribution.
    /// </summary>
    public BinghamDistribution() : this([T.Zero, T.Zero, T.Zero]) { }

    /// <summary>
    /// Creates a Bingham law from three finite concentration eigenvalues (relative differences determine the law).
    /// </summary>
    public BinghamDistribution(T[] concentrations)
    {
        MathGuard.ThrowIfNullOrLengthMismatch(concentrations, 3);
        MathGuard.ThrowIfAnyNotFinite(concentrations);

        var maximum = concentrations.Max();
        _concentrations = concentrations.Select(value => value - maximum).ToArray();

        MathGuard.ThrowIfAnyNotFinite(_concentrations, nameof(concentrations), "Concentration differences must be representable.");
    }

    private static T Tolerance => T.Max(T.CreateSaturating(1e-10), Numbers<T>.Four * (T.BitIncrement(T.One) - T.One));

    /// <summary>Gets the dimension of the ambient space.</summary>
    public int Dimension => 3;

    /// <summary>Gets the mean vector, which is zero by antipodal symmetry.</summary>
    public T[] Mean => [T.Zero, T.Zero, T.Zero];

    /// <summary>Checks membership in the unit sphere up to floating-point rounding.</summary>
    public bool Contains(T[] value) => value is not null && value.Length == Dimension
        && value.All(T.IsFinite)
        && T.Abs(value[0] * value[0] + value[1] * value[1] + value[2] * value[2] - T.One) <= Tolerance;

    /// <summary>Gets the concentration eigenvalues, shifted so their maximum is zero.</summary>
    public T[] Concentrations => (T[])_concentrations.Clone();

    /// <summary>
    /// Evaluates the unnormalized log density at a unit vector.
    /// </summary>
    public T LogKernel(T[] x)
    {
        MathGuard.ThrowIfNullOrLengthMismatch(x, 3);
        MathGuard.ThrowIfAnyNotFinite(x);

        var squaredLength = x[0] * x[0] + x[1] * x[1] + x[2] * x[2];
        MathGuard.ThrowIfGreaterThan(T.Abs(squaredLength - T.One), Tolerance, MathGuardExceptionKind.Argument, nameof(x), "Point must be a unit vector.");

        return _concentrations[0] * x[0] * x[0] + _concentrations[1] * x[1] * x[1] + _concentrations[2] * x[2] * x[2];
    }

    /// <inheritdoc />
    public T[] Sample(IRandom random)
    {
        MathGuard.ThrowIfNull(random);
        const int maximumAttempts = 1_000_000;

        for (var attempt = 0; attempt < maximumAttempts; attempt++)
        {
            var z = (T.One + T.One) * random.NextFloatingPoint<T>() - T.One;

            var angle = T.Tau * random.NextFloatingPoint<T>();
            var radius = T.Sqrt((T.One - z) * (T.One + z));

            var x = radius * T.Cos(angle);
            var y = radius * T.Sin(angle);

            var logKernel = _concentrations[0] * x * x + _concentrations[1] * y * y + _concentrations[2] * z * z;

            if (T.Log(UniformSampler.NextOpenUnit<T>(random)) <= logKernel)
                return [x, y, z];
        }

        throw new ArithmeticException("The Bingham rejection sampler exhausted its iteration budget.");
    }
}
