using System.Numerics;
using MathForge.Functions.Beta;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Sampling.Continuous;

public static class BetaSampler
{
    public static T Sample<T>(IRandom random, T alpha, T beta) where T : IFloatingPointIeee754<T>
    {
        ArgumentNullException.ThrowIfNull(random);

        MathArgumentException.ThrowIfNotFinite(alpha);
        MathArgumentException.ThrowIfNotFinite(beta);

        MathArgumentException.ThrowIfNegativeOrZero(alpha);
        MathArgumentException.ThrowIfNegativeOrZero(beta);

        if (alpha == T.One && beta == T.One)
            return random.NextFloatingPoint<T>();

        return T.CreateSaturating(SampleCore(random, double.CreateChecked(alpha), double.CreateChecked(beta)));
    }

    public static void Fill<T>(IRandom random, Span<T> destination, T alpha, T beta) where T : IFloatingPointIeee754<T>
    {
        ArgumentNullException.ThrowIfNull(random);

        MathArgumentException.ThrowIfNotFinite(alpha);
        MathArgumentException.ThrowIfNegativeOrZero(alpha);

        MathArgumentException.ThrowIfNotFinite(beta);
        MathArgumentException.ThrowIfNegativeOrZero(beta);

        var a = double.CreateChecked(alpha);
        var b = double.CreateChecked(beta);

        for (var i = 0; i < destination.Length; i++)
        {
            destination[i] = T.CreateSaturating(SampleCore(random, a, b));
        }
    }

    private static double SampleCore(IRandom random, double alpha, double beta)
    {
        if (alpha == 1.0 && beta == 1.0)
            return random.NextDouble();

        var logX = GammaSampler.SampleLog(random, alpha);
        var logY = GammaSampler.SampleLog(random, beta);

        var difference = logX - logY;

        switch (difference)
        {
            case double.NaN:
            {
                var functions = new BetaFunctions(alpha, beta);
                return functions.Quantile(random.NextDouble());
            }
            case >= 0.0: return 1.0 / (1.0 + Math.Exp(-difference));
            default:
            {
                var exp = Math.Exp(difference);
                return exp / (1.0 + exp);
            }
        }
    }
}