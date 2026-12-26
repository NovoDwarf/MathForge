using System.Numerics;
using MathForge.Abstractions;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.LinearAlgebra.Matrices;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling;

namespace MathForge.Distributions.Multivariate.Continuous;

/// <summary>
/// Symmetric elliptical alpha-stable distribution (not a general spectral-measure stable law).
/// </summary>
/// <remarks>
/// The parameterization is exp(i*t'*location - (t'*scale*t)^(alpha/2)). Sampling uses positive stable subordination; a general normalized density is not provided.
/// </remarks>
[Categories("Distributions", "Multivariate", "Continuous")]
public sealed class StableMultivariateDistribution : IDistribution<double[]>, ISupport<double[]>
{
    private readonly NormalMultivariateDistribution<double> _normal;

    /// <summary>
    /// Creates a two-dimensional symmetric stable distribution with alpha equal to two and identity scale.
    /// </summary>
    public StableMultivariateDistribution() : this(2, [0, 0], Matrix<double>.Identity(2)) { }

    /// <summary>
    /// Creates a symmetric stable law with exponent in (0, 2] and positive-definite scale.
    /// </summary>
    public StableMultivariateDistribution(double alpha, double[] location, Matrix<double> scale)
    {
        MathGuard.ThrowIfNotFinite(alpha);
        MathGuard.ThrowIfNegativeOrZero(alpha);
        MathGuard.ThrowIfGreaterThan(alpha, 2d);

        Alpha = alpha;

        _normal = new NormalMultivariateDistribution<double>(location, scale);
    }

    /// <summary>Gets the stability exponent.</summary>
    public double Alpha { get; }

    /// <summary>Gets the location vector (the mean exists only for alpha greater than one).</summary>
    public double[] Location => _normal.Mean;

    /// <summary>Indicates whether the ordinary mean exists.</summary>
    public bool HasMean => Alpha > 1;

    /// <summary>Indicates whether the covariance is finite.</summary>
    public bool HasCovariance => Alpha == 2;

    /// <summary>Gets the mean vector, or NaN coordinates when undefined.</summary>
    public double[] Mean => HasMean ? Location : Enumerable.Repeat(double.NaN, Dimension).ToArray();

    /// <summary>Gets covariance (twice the scale for alpha equal to two); otherwise null.</summary>
    public Matrix<double>? Covariance
    {
        get
        {
            if (!HasCovariance) return null;
            var result = Scale;
            for (var row = 0; row < Dimension; row++)
            for (var column = 0; column < Dimension; column++)
                result[row, column] *= 2;
            return result;
        }
    }

    /// <summary>Gets the positive-definite scale, equal to half the covariance when alpha is two.</summary>
    public Matrix<double> Scale => _normal.Covariance;

    /// <summary>
    /// Evaluates the characteristic function of the selected symmetric stable law.
    /// </summary>
    public Complex CharacteristicFunction(double[] t)
    {
        var (phase, quadratic) = _normal.CharacteristicArguments(t);
        return Complex.FromPolarCoordinates(Math.Exp(-Math.Pow(quadratic, Alpha / 2)), phase);
    }

    /// <summary>Gets the outcome dimension.</summary>
    public int Dimension => _normal.Dimension;

    /// <summary>Gets the unique mode.</summary>
    public double[] Mode => Location;

    /// <inheritdoc />
    public bool Contains(double[] value) => _normal.Contains(value);

    /// <inheritdoc />
    public double[] Sample(IRandom random)
    {
        MathGuard.ThrowIfNull(random);

        if (Alpha == 2)
            return _normal.SampleScaled(random, Math.Sqrt(2));

        // Kanter's positive stable variable, computed in log space before taking the square root.
        var beta = Alpha / 2;

        MathGuard.ThrowIfNegativeOrZero(beta, MathGuardExceptionKind.Arithmetic, null, "Half the stability exponent is not representable.");

        var angle = Math.PI * UniformSampler.NextOpenUnit<double>(random);
        var exponential = ExponentialSampler.Sample<double>(random);
        var logScale = 0.5 * (Math.Log(2) + Math.Log(Math.Sin(beta * angle))
                               - Math.Log(Math.Sin(angle)) / beta
                               + (1 - beta) / beta * (Math.Log(Math.Sin((1 - beta) * angle)) - Math.Log(exponential)));

        var scale = Math.Exp(logScale);

        MathGuard.ThrowIfNotFinite(scale, MathGuardExceptionKind.Arithmetic, null, "Stable sample exceeded the numeric range.");

        return _normal.SampleScaled(random, scale);
    }
}
