using MathForge.Core.Attributes;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling;

namespace MathForge.Distributions.Directional.Spherical;

/// <summary>
/// Models directions on the unit sphere with a preferred direction and elliptical concentration.
/// </summary>
[Categories("Distributions", "Spherical", "Multivariate")]
public sealed class KentDistribution : Distribution<double[]>
{
    private readonly double[] _gamma1;
    private readonly double[] _gamma2;
    private readonly double[] _gamma3;

    private readonly double _logNormalizationConstant;
    
    /// <summary>
    /// Creates a Kent distribution with its default directions and unit concentration.
    /// </summary>
    public KentDistribution() : this(1, 0, [1, 0, 0], [0, 1, 0]) { }

    /// <summary>
    /// Creates a Kent distribution in the frame described by two orthogonal directions.
    /// </summary>
    /// <param name="kappa">Positive concentration.</param>
    /// <param name="beta">Nonnegative ellipticity, strictly less than half the concentration.</param>
    /// <param name="meanDirection">Nonzero preferred direction.</param>
    /// <param name="majorAxis">Nonzero direction perpendicular to the preferred direction.</param>
    public KentDistribution(double kappa, double beta, double[] meanDirection, double[] majorAxis)
    {
        MathGuard.ThrowIfNotFinite(kappa, MathGuardExceptionKind.Argument, nameof(kappa), "Kappa must be finite.");
        MathGuard.ThrowIfNegativeOrZero(kappa, message: "Kappa must be greater than 0.");
        MathGuard.ThrowIfNotFinite(beta, MathGuardExceptionKind.Argument, nameof(beta), "Beta must be finite.");
        MathGuard.ThrowIfNegative(beta, message: "Beta must be greater than or equal to 0.");
        MathGuard.ThrowIfGreaterThanOrEqual(2 * beta, kappa, MathGuardExceptionKind.OutOfRange, nameof(beta), "Beta must satisfy 2 * Beta < Kappa.");
       
        ValidateDirection(meanDirection, nameof(meanDirection));
        ValidateDirection(majorAxis, nameof(majorAxis));

        Kappa = kappa;
        Beta = beta;
        
        _gamma1 = Normalize(meanDirection);
        _gamma2 = Normalize(majorAxis);
        
        MathGuard.ThrowIfGreaterThan(Math.Abs(Dot(_gamma1, _gamma2)), 1e-10, MathGuardExceptionKind.Argument, nameof(majorAxis), "MajorAxis must be orthogonal to MeanDirection.");
       
        _gamma3 = Normalize(Cross(_gamma1, _gamma2));
        _gamma2 = Cross(_gamma3, _gamma1);
       
        _logNormalizationConstant = CalculateLogNormalizationConstant();
    }

    /// <summary>Returns a copy of the principal direction.</summary>
    public double[] Mean => (double[])_gamma1.Clone();

    /// <summary>Returns a copy of the direction of peak density.</summary>
    public double[] Mode => (double[])_gamma1.Clone();

    /// <summary>Gets the integral used to normalize the directional density.</summary>
    public double NormalizationConstant => Math.Exp(LogNormalizationConstant);

    /// <summary>Gets the natural logarithm of the normalization constant.</summary>
    public double LogNormalizationConstant => Kappa + _logNormalizationConstant;

    /// <summary>Gets the concentration around the mean direction.</summary>
    public double Kappa { get; }

    /// <summary>Gets the parameter controlling the difference between the principal dispersions.</summary>
    public double Beta { get; }

    /// <summary>Gets the preferred direction of the spherical distribution.</summary>
    public double[] MeanDirection => (double[])_gamma1.Clone();

    /// <summary>Gets the reference direction for the major axis of dispersion.</summary>
    public double[] MajorAxis => (double[])_gamma2.Clone();
    
    /// <summary>
    /// Draws an outcome from this distribution using the supplied random stream.
    /// </summary>
    /// <param name="random">
    /// Random stream from which to draw samples.
    /// </param>
    public override double[] Sample(IRandom random)
    {
        MathGuard.ThrowIfNull(random);

        const int maximumAttempts = 1_000_000;
        
        for (var attempt = 0; attempt < maximumAttempts; attempt++)
        {
            var x = SampleUniformSphere(random);
            var logAcceptance = GetLogKernel(x);

            if (NumericUtils.LessThanOrEqual(Math.Log(UniformSampler.NextOpenUnit<double>(random)), logAcceptance))
                return x;
        }
        
        throw new ArithmeticException("Kent rejection sampler exhausted its iteration budget.");
    }

    /// <summary>
    /// Evaluates the probability density at the supplied point.
    /// </summary>
    /// <param name="x">Outcome at which to evaluate the distribution.</param>
    public double ProbabilityDensity(double[] x)
    {
        ValidateVector(x, nameof(x));

        var logDensity = GetLogKernel(x) - _logNormalizationConstant;
        return Math.Exp(logDensity);
    }

    /// <summary>
    /// Returns the natural logarithm of the density at the supplied point.
    /// </summary>
    /// <param name="x">
    /// Outcome at which to evaluate the distribution.
    /// </param>
    public double LogProbabilityDensity(double[] x)
    {
        ValidateVector(x, nameof(x));

        return GetLogKernel(x) - _logNormalizationConstant;
    }

    /// <summary>Returns a textual representation of the value.</summary>
    public override string ToString()
        => $"Kent Distribution [Kappa = {Kappa:F3}, Beta = {Beta:F3}]";

    /// <summary>Tests whether the supplied value is equal to this instance.</summary>
    public override bool Equals(object? obj)
        => obj is KentDistribution other &&
           Kappa.Equals(other.Kappa) &&
           Beta.Equals(other.Beta) &&
           _gamma1.SequenceEqual(other._gamma1) &&
           _gamma2.SequenceEqual(other._gamma2);

    /// <summary>Computes a hash code consistent with value equality.</summary>
    public override int GetHashCode()
    {
        var hash = new HashCode();

        hash.Add(Kappa);
        hash.Add(Beta);

        foreach (var value in _gamma1)
            hash.Add(value);

        foreach (var value in _gamma2)
            hash.Add(value);

        return hash.ToHashCode();
    }

    // Shift the kernel by its maximum, kappa, before evaluating the density.
    private double GetLogKernel(double[] x)
    {
        var distance = 1 - Math.Clamp(Dot(_gamma1, x), -1, 1);
        var x3 = Dot(_gamma3, x);
      
        return -(Kappa - 2 * Beta) * distance - Beta * distance * distance - (2 * Beta * x3) * x3;
    }

    private double CalculateLogNormalizationConstant()
    {
        if (Beta == 0)
            return Math.Log(Math.Tau) + Math.Log(-double.ExpM1(-2 * Kappa)) - Math.Log(Kappa);

        // Choose a radial scale resolving the peak even when concentration grows.
        var linear = Kappa - 2 * Beta;
        var scale = Math.Max(1, Math.Max(linear, Math.Sqrt(Beta)));
        var upper = Math.Sqrt(Math.Min(2 * scale, 50));
        var amplitude = Math.Sqrt(Math.Max(1, Beta / scale));
        
        double Integrand(double rootCoordinate)
        {
            var coordinate = rootCoordinate * rootCoordinate;
            var distance = coordinate / scale;
            var radial = Beta * distance * (2 - distance);
            var scaledLinear = linear / scale * coordinate;
            var scaledQuadratic = Beta / scale / scale * coordinate * coordinate;
            return 2 * rootCoordinate * Math.Exp(-scaledLinear - scaledQuadratic) * (amplitude * ScaledBesselI0(radial));
        }

        // Adaptive Simpson quadrature, in peak-relative coordinates.
        var middle = upper / 2;
        
        var left = Integrand(0);
        var center = Integrand(middle);
        var right = Integrand(upper);
        var integral = Integrate(0, upper, left, center, right, upper * (left + 4 * center + right) / 6, 1e-12, 24);
       
        return Math.Log(Math.Tau) + Math.Log(integral) - Math.Log(scale) - Math.Log(amplitude);

        double Integrate(double a, double b, double fa, double fm, double fb, double estimate, double tolerance, int depth)
        {
            var m = (a + b) / 2;
            
            var fl = Integrand((a + m) / 2);
            var fr = Integrand((m + b) / 2);
            
            var first = (m - a) * (fa + 4 * fl + fm) / 6;
            var second = (b - m) * (fm + 4 * fr + fb) / 6;
            var error = first + second - estimate;
           
            if (depth == 0 || Math.Abs(error) <= 15 * tolerance)
                return first + second + error / 15;
            
            return Integrate(a, m, fa, fl, fm, first, tolerance / 2, depth - 1)
                   + Integrate(m, b, fm, fr, fb, second, tolerance / 2, depth - 1);
        }
    }

    private static double ScaledBesselI0(double x)
    {
        if (x < 3.75)
        {
            var y = x / 3.75;
            y *= y;

            return Math.Exp(-x) * (1.0 +
                   y * (3.5156229 +
                   y * (3.0899424 +
                   y * (1.2067492 +
                   y * (0.2659732 +
                   y * (0.0360768 +
                   y * 0.0045813))))));
        }

        var y2 = 3.75 / x;

        return 1 / Math.Sqrt(x) *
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
        var scale = vector.Max(Math.Abs);
       
        MathGuard.ThrowIfNegativeOrZero(scale, MathGuardExceptionKind.Argument, null, "Vector cannot have zero length.");
        
        var scaled = vector.Select(value => value / scale).ToArray();
        var length = Math.Sqrt(Dot(scaled, scaled));

        MathGuard.ThrowIfNegativeOrZero(length, MathGuardExceptionKind.Argument, null, "Vector cannot have zero length.");

        return
        [
            scaled[0] / length,
            scaled[1] / length,
            scaled[2] / length
        ];
    }

    private static void ValidateDirection(double[] vector, string parameterName)
    {
        MathGuard.ThrowIfNullOrLengthMismatch(vector, 3, parameterName, "Direction must contain exactly 3 components.");
        MathGuard.ThrowIfAnyNotFinite(vector.AsSpan(), MathGuardExceptionKind.Argument, parameterName, "Direction must contain finite values.");
        MathGuard.ThrowIfNegativeOrZero(vector.Max(Math.Abs), MathGuardExceptionKind.Argument, parameterName, "Direction cannot have zero length.");
    }

    private static void ValidateVector(double[] vector, string parameterName)
    {
        MathGuard.ThrowIfNullOrLengthMismatch(vector, 3, parameterName, "Point must contain exactly 3 components.");
        MathGuard.ThrowIfAnyNotFinite(vector.AsSpan(), MathGuardExceptionKind.Argument, parameterName, "Point must contain finite values.");

        var lengthSquared = Dot(vector, vector);

        MathGuard.ThrowIfGreaterThan(Math.Abs(lengthSquared - 1.0), 1e-8, MathGuardExceptionKind.Argument, parameterName, "Point must be a unit vector.");
    }
}
