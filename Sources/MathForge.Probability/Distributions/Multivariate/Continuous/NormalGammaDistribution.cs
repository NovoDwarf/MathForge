using MathForge.Core;
using MathForge.Core.Attributes;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Multivariate.Continuous;

/// <summary>Models a normal location together with a gamma-distributed precision.</summary>
[Categories("Distributions", "Multivariate", "Continious")]
public partial class NormalGammaDistribution : MathEntity
{
    /// <summary>Gets the conditional normal location.</summary>
    [EntityParameter(nameof(Mu))]
    public double Mu { get; private set; } = 0.0;

    /// <summary>Gets the multiplier relating conditional precision to the gamma variate.</summary>
    [EntityParameter(nameof(Kappa))]
    public double Kappa { get; private set; } = 1.0;

    /// <summary>Gets the gamma shape parameter.</summary>
    [EntityParameter(nameof(Alpha))]
    public double Alpha { get; private set; } = 1.0;

    /// <summary>Gets the rate parameter of the gamma precision.</summary>
    [EntityParameter(nameof(Beta))]
    public double Beta { get; private set; } = 1.0;

    /// <summary>Gets the expected location and precision in that order.</summary>
    public double[] Mean => GetMean();

    /// <summary>Gets the covariance matrix of the location and precision.</summary>
    public double[,] Covariance => GetCovariance();

    /// <summary>Evaluates the probability density at the supplied point.</summary>
    /// <param name="x">Outcome at which to evaluate the distribution.</param>
    public double ProbabilityDensity(double[] x)
    {
        ValidateVector(x);

        var mu = x[0];
        var tau = x[1];

        if (NumericUtils.LessThanOrEqual(tau, 0.0))
            return 0.0;

        return Math.Exp(GetLogProbabilityDensity(mu, tau));
    }

    /// <summary>Returns the natural logarithm of the density at the supplied point.</summary>
    /// <param name="x">Outcome at which to evaluate the distribution.</param>
    public double LogProbabilityDensity(double[] x)
    {
        ValidateVector(x);

        return GetLogProbabilityDensity(x[0], x[1]);
    }

    /// <summary>Draws an outcome from this distribution using the supplied random stream.</summary>
    /// <param name="random">Random stream from which to draw samples.</param>
    public double[] Sample(IRandom random)
    {
        MathGuard.ThrowIfNull(random);

        var tau = SampleGamma(random, Alpha, Beta);
        var standardNormal = SampleStandardNormal(random);

        var sigma = 1.0 / Math.Sqrt(Kappa * tau);
        var mu = Mu + sigma * standardNormal;

        return [mu, tau];
    }

    /// <summary>Returns a textual representation of the value.</summary>
    public override string ToString()
    {
        return $"Normal-Gamma Distribution [Mu = {Mu:F3}, Kappa = {Kappa:F3}, Alpha = {Alpha:F3}, Beta = {Beta:F3}]";
    }

    /// <summary>Tests whether the supplied value is equal to this instance.</summary>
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

    /// <summary>Checks the configuration before evaluation and throws for an invalid setting.</summary>
    protected void Validate()
    {
        MathGuard.ThrowIfNotFinite(Mu, MathGuardExceptionKind.Argument, nameof(Mu), "Mu must be finite.");

        MathGuard.ThrowIfNotFinite(Kappa, MathGuardExceptionKind.Argument, nameof(Kappa), "Kappa must be finite.");

        MathGuard.ThrowIfNotFinite(Alpha, MathGuardExceptionKind.Argument, nameof(Alpha), "Alpha must be finite.");

        MathGuard.ThrowIfNotFinite(Beta, MathGuardExceptionKind.Argument, nameof(Beta), "Beta must be finite.");

        MathGuard.ThrowIfNegativeOrZero(Kappa, nameof(Kappa), "Kappa must be greater than 0.");

        MathGuard.ThrowIfNegativeOrZero(Alpha, nameof(Alpha), "Alpha must be greater than 0.");

        MathGuard.ThrowIfNegativeOrZero(Beta, nameof(Beta), "Beta must be greater than 0.");
    }

    private double GetLogProbabilityDensity(double mu, double tau)
    {
        if (NumericUtils.LessThanOrEqual(tau, 0.0))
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

    private double[] GetMean() => [Mu, Alpha / Beta];

    private double[,] GetCovariance()
    {
        var varianceTau = Alpha / Math.Pow(Beta, 2.0);
        var varianceMu = NumericUtils.GreaterThan(Alpha, 1.0)
            ? Beta / (Kappa * (Alpha - 1.0))
            : double.PositiveInfinity;

        return new[,]
        {
            { varianceMu, 0.0 },
            { 0.0, varianceTau }
        };
    }

    private static double SampleGamma(IRandom random, double shape, double rate)
    {
        if (NumericUtils.LessThan(shape, 1.0))
        {
            var u = random.NextDouble();

            return SampleGamma(random, shape + 1.0, rate) * Math.Pow(u, 1.0 / shape);
        }

        var d = shape - 1.0 / 3.0;
        var c = 1.0 / Math.Sqrt(9.0 * d);

        while (true)
        {
            var x = SampleStandardNormal(random);
            var v = 1.0 + c * x;

            if (NumericUtils.LessThanOrEqual(v, 0.0))
                continue;

            v *= v * v;

            var u = random.NextDouble();

            if (NumericUtils.LessThan(u, 1.0 - 0.0331 * x * x * x * x))
                return d * v / rate;

            if (NumericUtils.LessThan(Math.Log(u), 0.5 * x * x + d * (1.0 - v + Math.Log(v))))
                return d * v / rate;
        }
    }

    private static double SampleStandardNormal(IRandom random)
    {
        var u1 = random.NextDouble();
        var u2 = random.NextDouble();

        return Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
    }

    private static void ValidateVector(double[] x)
    {
        MathGuard.ThrowIfNullOrLengthMismatch(x, 2, nameof(x), "Point must contain exactly 2 components.");

        MathGuard.ThrowIfAnyNotFinite(x.AsSpan(), MathGuardExceptionKind.Argument, nameof(x), "Point must contain finite values.");
    }
}