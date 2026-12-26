using MathForge.Core;
using MathForge.Core.Attributes;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Directional.Spherical;

/// <summary>Models directions on the unit sphere with a preferred direction and elliptical concentration.</summary>
[Categories("Distributions", "Circular", "Bivariate")]
public partial class KentDistribution : MathEntity
{
    // TODO: rework this class to distribution

    /// <summary>Returns a copy of the principal direction.</summary>
    public double[] Mean => (double[])_gamma1.Clone();

    /// <summary>Returns a copy of the direction of peak density.</summary>
    public double[] Mode => (double[])_gamma1.Clone();

    /// <summary>Gets the integral used to normalize the directional density.</summary>
    public double NormalizationConstant => Math.Exp(_logNormalizationConstant);

    /// <summary>Gets the concentration around the mean direction.</summary>
    [EntityParameter(nameof(Kappa))]
    public double Kappa { get; private set; } = 1.0;

    /// <summary>Gets the parameter controlling the difference between the principal dispersions.</summary>
    [EntityParameter(nameof(Beta))]
    public double Beta { get; private set; }

    /// <summary>Gets the preferred direction of the spherical distribution.</summary>
    [EntityParameter(nameof(MeanDirection))]
    public double[] MeanDirection { get; private set; } = [1.0, 0.0, 0.0];

    /// <summary>Gets the reference direction for the major axis of dispersion.</summary>
    [EntityParameter(nameof(MajorAxis))]
    public double[] MajorAxis { get; private set; } = [0.0, 1.0, 0.0];

    private double[] _gamma1 = [];
    private double[] _gamma2 = [];
    private double[] _gamma3 = [];

    private double _logNormalizationConstant;

    /// <summary>Draws an outcome from this distribution using the supplied random stream.</summary>
    /// <param name="random">Random stream from which to draw samples.</param>
    public double[] Sample(IRandom random)
    {
        MathGuard.ThrowIfNull(random);

        while (true)
        {
            var x = SampleUniformSphere(random);
            var logAcceptance = GetLogKernel(x) - GetMaximumLogKernel();

            if (NumericUtils.LessThanOrEqual(Math.Log(random.NextDouble()), logAcceptance))
                return x;
        }
    }

    /// <summary>Evaluates the probability density at the supplied point.</summary>
    /// <param name="x">Outcome at which to evaluate the distribution.</param>
    public double ProbabilityDensity(double[] x)
    {
        ValidateVector(x, nameof(x));

        var logDensity = GetLogKernel(x) - _logNormalizationConstant;
        return Math.Exp(logDensity);
    }

    /// <summary>Returns the natural logarithm of the density at the supplied point.</summary>
    /// <param name="x">Outcome at which to evaluate the distribution.</param>
    public double LogProbabilityDensity(double[] x)
    {
        ValidateVector(x, nameof(x));

        return GetLogKernel(x) - _logNormalizationConstant;
    }

    /// <summary>Returns a textual representation of the value.</summary>
    public override string ToString()
    {
        return $"Kent Distribution [Kappa = {Kappa:F3}, Beta = {Beta:F3}]";
    }

    /// <summary>Tests whether the supplied value is equal to this instance.</summary>
    public override bool Equals(object? obj)
    {
        return obj is KentDistribution other &&
               Kappa.Equals(other.Kappa) &&
               Beta.Equals(other.Beta) &&
               MeanDirection.SequenceEqual(other.MeanDirection) &&
               MajorAxis.SequenceEqual(other.MajorAxis);
    }

    /// <summary>Computes a hash code consistent with value equality.</summary>
    public override int GetHashCode()
    {
        var hash = new HashCode();

        hash.Add(Kappa);
        hash.Add(Beta);

        foreach (var value in MeanDirection)
            hash.Add(value);

        foreach (var value in MajorAxis)
            hash.Add(value);

        return hash.ToHashCode();
    }

    /// <summary>Checks the configuration before evaluation and throws for an invalid setting.</summary>
    protected void Validate()
    {
        ValidateParameters();
        BuildCoordinateSystem();

        _logNormalizationConstant = CalculateLogNormalizationConstant();
    }

    private void ValidateParameters()
    {
        MathGuard.ThrowIfNotFinite(Kappa, MathGuardExceptionKind.Argument, nameof(Kappa), "Kappa must be finite.");

        MathGuard.ThrowIfNegativeOrZero(Kappa, message: "Kappa must be greater than 0.");

        MathGuard.ThrowIfNotFinite(Beta, MathGuardExceptionKind.Argument, nameof(Beta), "Beta must be finite.");

        MathGuard.ThrowIfNegative(Beta, message: "Beta must be greater than or equal to 0.");

        MathGuard.ThrowIfGreaterThanOrEqual(2.0 * Beta, Kappa, MathGuardExceptionKind.OutOfRange, nameof(Beta), "Beta must satisfy 2 * Beta < Kappa.");

        ValidateDirection(MeanDirection, nameof(MeanDirection));
        ValidateDirection(MajorAxis, nameof(MajorAxis));

        var dot = Dot(MeanDirection, MajorAxis);

        MathGuard.ThrowIfGreaterThan(Math.Abs(dot), 1e-10, MathGuardExceptionKind.Argument, nameof(MajorAxis), "MajorAxis must be orthogonal to MeanDirection.");
    }

    private void BuildCoordinateSystem()
    {
        _gamma1 = Normalize(MeanDirection);
        _gamma2 = Normalize(MajorAxis);
        _gamma3 = Normalize(Cross(_gamma1, _gamma2));
    }

    private double GetLogKernel(double[] x)
    {
        var x1 = Dot(_gamma1, x);
        var x2 = Dot(_gamma2, x);
        var x3 = Dot(_gamma3, x);

        return Kappa * x1 + Beta * (x2 * x2 - x3 * x3);
    }

    private double GetMaximumLogKernel()
    {
        return Kappa + Beta;
    }

    private double CalculateLogNormalizationConstant()
    {
        const int intervals = 256;

        var maximum = GetMaximumLogKernel();
        var step = 2.0 / intervals;

        var sum = 0.0;

        for (var i = 0; i <= intervals; i++)
        {
            var z = -1.0 + i * step;

            var radial = betaTerm(z);
            var logValue = Kappa * z + Math.Log(ModifiedBesselI0(radial));

            var value = Math.Exp(logValue - maximum);

            var coefficient = i switch
            {
                0 => 1.0,
                intervals => 1.0,
                _ when i % 2 == 0 => 2.0,
                _ => 4.0
            };

            sum += coefficient * value;
        }

        var integral = sum * step / 3.0;

        return maximum +
               Math.Log(2.0 * Math.PI * integral);
    }

    private double betaTerm(double z)
    {
        return Beta * (1.0 - z * z);
    }

    private static double ModifiedBesselI0(double x)
    {
        var ax = Math.Abs(x);

        if (NumericUtils.LessThan(ax, 3.75))
        {
            var y = x / 3.75;
            y *= y;

            return 1.0 +
                   y * (3.5156229 +
                   y * (3.0899424 +
                   y * (1.2067492 +
                   y * (0.2659732 +
                   y * (0.0360768 +
                   y * 0.0045813)))));
        }

        var y2 = 3.75 / ax;

        return Math.Exp(ax) / Math.Sqrt(ax) *
               (0.39894228 +
                y2 * (0.01328592 +
                y2 * (0.00225319 +
                y2 * (-0.00157565 +
                y2 * (0.00916281 +
                y2 * (-0.02057706 +
                y2 * (0.02635537 +
                y2 * (-0.01647633 +
                y2 * 0.00392377))))))));
    }

    private static double[] SampleUniformSphere(IRandom random)
    {
        var z = 2.0 * random.NextDouble() - 1.0;
        var phi = 2.0 * Math.PI * random.NextDouble();

        var radius = Math.Sqrt(1.0 - z * z);

        return
        [
            radius * Math.Cos(phi),
            radius * Math.Sin(phi),
            z
        ];
    }

    private static double Dot(double[] a, double[] b)
    {
        return a[0] * b[0] +
               a[1] * b[1] +
               a[2] * b[2];
    }

    private static double[] Cross(double[] a, double[] b)
    {
        return
        [
            a[1] * b[2] - a[2] * b[1],
            a[2] * b[0] - a[0] * b[2],
            a[0] * b[1] - a[1] * b[0]
        ];
    }

    private static double[] Normalize(double[] vector)
    {
        var length = Math.Sqrt(Dot(vector, vector));

        MathGuard.ThrowIfNegativeOrZero(length, MathGuardExceptionKind.Argument, null, "Vector cannot have zero length.");

        return
        [
            vector[0] / length,
            vector[1] / length,
            vector[2] / length
        ];
    }

    private static void ValidateDirection(double[] vector, string parameterName)
    {
        MathGuard.ThrowIfNullOrLengthMismatch(vector, 3, parameterName, "Direction must contain exactly 3 components.");

        MathGuard.ThrowIfAnyNotFinite(vector.AsSpan(), MathGuardExceptionKind.Argument, parameterName, "Direction must contain finite values.");

        MathGuard.ThrowIfLessThanOrEqual(Dot(vector, vector), 1e-20, MathGuardExceptionKind.Argument, parameterName, "Direction cannot have zero length.");
    }

    private static void ValidateVector(double[] vector, string parameterName)
    {
        MathGuard.ThrowIfNullOrLengthMismatch(vector, 3, parameterName, "Point must contain exactly 3 components.");

        var lengthSquared = Dot(vector, vector);

        MathGuard.ThrowIfGreaterThan(Math.Abs(lengthSquared - 1.0), 1e-8, MathGuardExceptionKind.Argument, parameterName, "Point must be a unit vector.");
    }
}