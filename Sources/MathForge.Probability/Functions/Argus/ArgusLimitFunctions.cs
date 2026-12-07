using MathForge.Characteristics.Moments;
using MathForge.Numerical.Integration;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Integers;

namespace MathForge.Functions.Argus;

public static class ArgusLimitFunctions
{
    private const int IntegrationSteps = 2048;

    private const double M1 = 3.0 * Math.PI / 16.0;
    private const double M2 = 2.0 / 5.0;
    private const double M3 = 3.0 * Math.PI / 32.0;
    private const double M4 = 8.0 / 35.0;

    private static readonly double Mu2 = M2 - M1 * M1;
    private static readonly double Mu3 = M3 - 3.0 * M1 * M2 + 2.0 * M1 * M1 * M1;
    private static readonly double Mu4 = M4 - 4.0 * M1 * M3 + 6.0 * M1 * M1 * M2 - 3.0 * M1 * M1 * M1 * M1;

    public static double StandardDeviation { get; } = Math.Sqrt(Mu2);

    public static UnivariateMoments<double> Moments { get; } = new(
            M1,
            Mu2,
            Mu3 / (Mu2 * StandardDeviation),
            Mu4 / (Mu2 * Mu2) - 3.0);

    public static double RawMoment(double scale, int order)
    {
        MathArgumentException.ThrowIfNotFinite(scale);
        MathArgumentException.ThrowIfNegativeOrZero(scale);
        MathArgumentException.ThrowIfNegative(order);

        switch (order)
        {
            case 0: return 1.0;
            case 1: return scale * M1;
            default:
            {
                var normalized = NormalizedRawMoment(order);

                return Math.Exp(Math.Log(normalized) + order * Math.Log(scale));
            }
        }
    }

    public static double NormalizedRawMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        var odd = (order & 1) != 0;

        var result = odd ? M1 : 1.0;
        var start = odd ? 3L : 2L;

        for (var n = start; n <= order; n += 2) 
            result *= n / (n + 3.0);

        return result;
    }

    public static double CentralMoment(double scale, int order)
    {
        MathArgumentException.ThrowIfNotFinite(scale);
        MathArgumentException.ThrowIfNegativeOrZero(scale);
        MathArgumentException.ThrowIfNegative(order);

        switch (order)
        {
            case 0: return 1.0;
            case 1: return 0.0;
            case 2: return scale * (scale * Mu2);
        }

        var normalized = NormalizedCentralMoment(order);

        if (normalized == 0.0)
            return 0.0;

        return Math.CopySign(Math.Exp(Math.Log(Math.Abs(normalized)) + order * Math.Log(scale)), normalized);
    }

    public static double NormalizedCentralMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        return order switch
        {
            0 => 1.0,
            1 => 0.0,
            2 => Mu2,
            3 => Mu3,
            4 => Mu4,
            _ => Expectation(y => IntegerPower.Calculate(y - M1, order))
        };
    }

    public static double StandardizedMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        return order switch
        {
            0 => 1.0,
            1 => 0.0,
            2 => 1.0,
            3 => Moments.Skewness,
            4 => Moments.Kurtosis,
            _ => Expectation(y =>
            {
                var z = (y - M1) / StandardDeviation;
                return IntegerPower.Calculate(z, order);
            })
        };
    }

    private static double Expectation(Func<double, double> function)
    {
        return SimpsonIntegrator.Integrate(
            theta =>
            {
                var sin = Math.Sin(theta);
                var cos = Math.Cos(theta);

                return 3.0 * sin * cos * cos * function(sin);
            },
            0.0,
            Math.PI / 2.0,
            IntegrationSteps);
    }
    
}