using System.Numerics;
using MathForge.Abstractions;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.LinearAlgebra.Matrices;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Multivariate.Continuous;

/// <summary>
/// Multivariate Student t law with a positive-definite scale matrix, location and degrees of freedom.
/// </summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Multivariate", "Continuous")]
public sealed class StudentTMultivariateDistribution<T> : IDistribution<T[]>, ISupport<T[]>
    where T : IFloatingPointIeee754<T>
{
    private readonly NormalMultivariateDistribution<T> _normal;
    private readonly T _logNormalizer;

    /// <summary>
    /// Creates a two-dimensional Student t distribution with three degrees of freedom.
    /// </summary>
    public StudentTMultivariateDistribution() : this(Numbers<T>.Three, [T.Zero, T.Zero], Matrix<T>.Identity(2)) { }

    /// <summary>Creates a Student t law. The scale matrix is not generally its covariance.</summary>
    public StudentTMultivariateDistribution(T degreesOfFreedom, T[] location, Matrix<T> scale)
    {
        MathGuard.ThrowIfNotFinite(degreesOfFreedom);
        MathGuard.ThrowIfNegativeOrZero(degreesOfFreedom);
       
        DegreesOfFreedom = degreesOfFreedom;
       
        _normal = new NormalMultivariateDistribution<T>(location, scale);
        _logNormalizer = LogGammaRatioFunction.Calculate(degreesOfFreedom / (T.One + T.One), T.CreateChecked(Dimension) / (T.One + T.One))
                         - T.CreateChecked(Dimension) / (T.One + T.One) * (T.Log(degreesOfFreedom) + T.Log(T.Pi))
                         - _normal.LogSqrtDeterminant;
        
        MathGuard.ThrowIfNotFinite(_logNormalizer, MathGuardExceptionKind.Arithmetic, null, "The normalization constant exceeds the numeric range.");
    }

    /// <summary>Gets the positive degrees of freedom.</summary>
    public T DegreesOfFreedom { get; }

    /// <summary>Gets the dimension of the outcome.</summary>
    public int Dimension => _normal.Dimension;

    /// <summary>Returns a copy of the location vector.</summary>
    public T[] Location => _normal.Mean;

    /// <summary>Returns a copy of the scale matrix.</summary>
    public Matrix<T> Scale => _normal.Covariance;

    /// <summary>Gets the unique mode, equal to the location vector.</summary>
    public T[] Mode => Location;

    /// <summary>The mean exists exactly when the degrees of freedom exceed one.</summary>
    public bool HasMean => DegreesOfFreedom > T.One;

    /// <summary>The covariance exists exactly when the degrees of freedom exceed two.</summary>
    public bool HasCovariance => DegreesOfFreedom > T.One + T.One;

    /// <summary>Gets the mean vector, or a vector of NaN values when undefined.</summary>
    public T[] Mean => HasMean ? Location : Enumerable.Repeat(T.NaN, Dimension).ToArray();

    /// <summary>Gets the covariance matrix when finite; otherwise null.</summary>
    public Matrix<T>? Covariance
    {
        get
        {
            if (!HasCovariance)
                return null;
            
            var result = Scale;
            var multiplier = T.One + (T.One + T.One) / (DegreesOfFreedom - (T.One + T.One));
           
            for (var row = 0; row < Dimension; row++)
            for (var column = 0; column < Dimension; column++)
                result[row, column] *= multiplier;
            
            return result;
        }
    }

    /// <inheritdoc />
    public bool Contains(T[] value) => _normal.Contains(value);

    /// <summary>Evaluates the probability density.</summary>
    public T ProbabilityDensity(T[] x) => T.Exp(LogProbabilityDensity(x));

    /// <summary>Evaluates the logarithm of the probability density.</summary>
    public T LogProbabilityDensity(T[] x)
        => _logNormalizer - (DegreesOfFreedom / (T.One + T.One) + T.CreateChecked(Dimension) / (T.One + T.One)) * LogMath.LogAddExp(T.Zero, _normal.LogSquaredDistance(x) - T.Log(DegreesOfFreedom));

    /// <inheritdoc />
    public T[] Sample(IRandom random)
    {
        MathGuard.ThrowIfNull(random);
        
        var logChiSquare = GammaSampler<T>.SampleLog(random, DegreesOfFreedom / (T.One + T.One)) + T.Log(T.One + T.One);
        var multiplier = T.Exp((T.Log(DegreesOfFreedom) - logChiSquare) / (T.One + T.One));
        
        return _normal.SampleScaled(random, multiplier);
    }
}
