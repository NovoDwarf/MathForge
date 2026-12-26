using MathForge.Core.Attributes;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.Distributions.Univariate.Continuous.Normal;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Multivariate.Continuous;

/// <summary>
/// Models a normal location together with a gamma-distributed precision.
/// </summary>
[Categories("Distributions", "Multivariate", "Continuous")]
public sealed class NormalGammaDistribution : Distribution<double[]>
{
    /// <summary>
    /// Creates a standard normal-gamma distribution.
    /// </summary>
    public NormalGammaDistribution() : this(0, 1, 1, 1) { }

    /// <summary>Creates a normal-gamma distribution parameterized by location, precision multiplier, shape and rate.</summary>
    /// <param name="mu">Finite normal location.</param>
    /// <param name="kappa">Positive precision multiplier.</param>
    /// <param name="alpha">Positive gamma shape.</param>
    /// <param name="beta">Positive gamma rate.</param>
    public NormalGammaDistribution(double mu, double kappa, double alpha, double beta)
    {
        MathGuard.ThrowIfNotFinite(mu);
        MathGuard.ThrowIfNotPositiveFinite(kappa);
        MathGuard.ThrowIfNotPositiveFinite(alpha);
        MathGuard.ThrowIfNotPositiveFinite(beta);

        Mu = mu;
        Kappa = kappa;
        Alpha = alpha;
        Beta = beta;
    }

    /// <summary>Gets the conditional normal location.</summary>
    public double Mu { get; }

    /// <summary>Gets the multiplier relating conditional precision to the gamma variate.</summary>
    public double Kappa { get; }

    /// <summary>Gets the gamma shape parameter.</summary>
    public double Alpha { get; }

    /// <summary>Gets the rate parameter of the gamma precision.</summary>
    public double Beta { get; }

    /// <summary>Gets the expected location and precision in that order.</summary>
    public double[] Mean => GetMean();

    /// <summary>Gets the covariance matrix of the location and precision.</summary>
    public double[,] Covariance => GetCovariance();

    /// <summary>
    /// Evaluates the probability density at the supplied point.
    /// </summary>
    /// <param name="x">
    /// Outcome at which to evaluate the distribution.
    /// </param>
    public double ProbabilityDensity(double[] x)
    {
        ValidateVector(x);

        var mu = x[0];
        var tau = x[1];

        if (tau <= 0)
            return 0.0;

        return Math.Exp(GetLogProbabilityDensity(mu, tau));
    }

    /// <summary>
    /// Returns the natural logarithm of the density at the supplied point.
    /// </summary>
    /// <param name="x">
    /// Outcome at which to evaluate the distribution.
    /// </param>
    public double LogProbabilityDensity(double[] x)
    {
        ValidateVector(x);
        return GetLogProbabilityDensity(x[0], x[1]);
    }

    /// <summary>
    /// Draws an outcome from this distribution using the supplied random stream.
    /// </summary>
    /// <param name="random">
    /// Random stream from which to draw samples.
    /// </param>
    public override double[] Sample(IRandom random)
    {
        MathGuard.ThrowIfNull(random);

        var logTau = GammaSampler<double>.SampleLog(random, Alpha) - Math.Log(Beta);
        var tau = Math.Exp(logTau);
        var standardNormal = NormalSampler<double>.Sample(random);

        var sigma = Math.Exp(-0.5 * (Math.Log(Kappa) + logTau));
        var mu = Math.FusedMultiplyAdd(sigma, standardNormal, Mu);

        return [mu, tau];
    }

    /// <summary>
    /// Returns a textual representation of the value.
    /// </summary>
    public override string ToString()
        => $"Normal-Gamma Distribution [Mu = {Mu:F3}, Kappa = {Kappa:F3}, Alpha = {Alpha:F3}, Beta = {Beta:F3}]";

    /// <summary>
    /// Tests whether the supplied value is equal to this instance.
    /// </summary>
    public override bool Equals(object? obj)
    {
        return obj is NormalGammaDistribution other &&
               Mu.Equals(other.Mu) &&
               Kappa.Equals(other.Kappa) &&
               Alpha.Equals(other.Alpha) &&
               Beta.Equals(other.Beta);
    }

    /// <summary>Computes a hash code consistent with value equality.</summary>
    public override int GetHashCode()
    {
        return HashCode.Combine(Mu, Kappa, Alpha, Beta);
    }

    private double GetLogProbabilityDensity(double mu, double tau)
    {
        if (tau <= 0)
            return double.NegativeInfinity;

        return
            0.5 * Math.Log(Kappa)
            + Alpha * Math.Log(Beta)
            - 0.5 * Math.Log(2.0 * Math.PI)
            - LogGammaFunction.Calculate(Alpha)
            + (Alpha - 0.5) * Math.Log(tau)
            - Beta * tau
            - 0.5 * Kappa * tau * Math.Pow(mu - Mu, 2.0);
    }

    private double[] GetMean() => [Alpha > 0.5 ? Mu : double.NaN, Alpha / Beta];

    private double[,] GetCovariance()
    {
        var varianceTau = Alpha / Beta / Beta;
        var varianceMu = Alpha > 1
            ? Beta / (Kappa * (Alpha - 1.0))
            : Alpha > 0.5 ? double.PositiveInfinity : double.NaN;

        return new[,]
        {
            { varianceMu, Alpha > 1 ? 0.0 : double.NaN },
            { Alpha > 1 ? 0.0 : double.NaN, varianceTau }
        };
    }

    private static void ValidateVector(double[] x)
    {
        MathGuard.ThrowIfNullOrLengthMismatch(x, 2, nameof(x), "Point must contain exactly 2 components.");
        MathGuard.ThrowIfAnyNotFinite(x.AsSpan(), MathGuardExceptionKind.Argument, nameof(x), "Point must contain finite values.");
    }
}
