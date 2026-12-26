using System.Numerics;
using MathForge.Abstractions;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.LinearAlgebra.Matrices;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Multivariate.Continuous;

/// <summary>
/// Symmetric elliptical multivariate Laplace distribution defined by an exponential variance mixture of normals.
/// </summary>
/// <remarks>
/// The scale matrix is its covariance. Sampling and characteristic function are provided; no density approximation is used.
/// </remarks>
[Categories("Distributions", "Multivariate", "Continuous")]
public sealed class LaplaceMultivariateDistribution : IDistribution<double[]>, ISupport<double[]>
{
    private readonly NormalMultivariateDistribution<double> _normal;

    /// <summary>
    /// Creates a centered two-dimensional Laplace distribution with identity covariance.
    /// </summary>
    public LaplaceMultivariateDistribution() : this([0, 0], Matrix<double>.Identity(2)) { }

    /// <summary>Creates a law with the specified location and positive-definite covariance.</summary>
    public LaplaceMultivariateDistribution(double[] location, Matrix<double> covariance)
    {
        _normal = new NormalMultivariateDistribution<double>(location, covariance);
    }

    /// <summary>Gets the mean vector.</summary>
    public double[] Mean => _normal.Mean;

    /// <summary>Gets a copy of the covariance matrix.</summary>
    public Matrix<double> Covariance => _normal.Covariance;

    /// <summary>
    /// Evaluates exp(i*t'*mean) / (1 + t'*covariance*t/2).
    /// </summary>
    public Complex CharacteristicFunction(double[] t)
    {
        var (phase, quadratic) = _normal.CharacteristicArguments(t);
        return Complex.FromPolarCoordinates(1 / (1 + 0.5 * quadratic), phase);
    }

    /// <summary>Gets the outcome dimension.</summary>
    public int Dimension => _normal.Dimension;

    /// <summary>Gets the unique mode.</summary>
    public double[] Mode => Mean;

    /// <inheritdoc />
    public bool Contains(double[] value) => _normal.Contains(value);

    /// <inheritdoc />
    public double[] Sample(IRandom random)
    {
        MathGuard.ThrowIfNull(random);

        var scale = Math.Sqrt(ExponentialSampler.Sample<double>(random));

        return _normal.SampleScaled(random, scale);
    }
}
