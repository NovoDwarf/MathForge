using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Sampling.Continuous;

public static class GammaSampler
{
    public static T Sample<T>(IRandom random, T shape) where T : IFloatingPointIeee754<T>
    {
        return T.Exp(SampleLog(random, shape));
    }

    public static T Sample<T>(IRandom random, T shape, T scale) where T : IFloatingPointIeee754<T>
    {
        MathArgumentException.ThrowIfNotFinite(scale);
        MathArgumentException.ThrowIfNegativeOrZero(scale);
  
        return T.Exp(SampleLog(random, shape) + T.Log(scale));
    }

    public static T SampleLog<T>(IRandom random, T shape) where T : IFloatingPointIeee754<T>
    {
        ArgumentNullException.ThrowIfNull(random);
        MathArgumentException.ThrowIfNotFinite(shape);
        MathArgumentException.ThrowIfNegativeOrZero(shape);

        return T.CreateSaturating(SampleLogCore(random, double.CreateChecked(shape)));
    }

    private static double SampleLogCore(IRandom random, double shape)
    {
        switch (shape)
        {
            case 1.0: return Math.Log(ExponentialSampler.Sample<double>(random));
            case < 1.0:
            {
                var u = UniformSampler.NextOpenUnit(random);
                return SampleLogCore(random, shape + 1.0) + Math.Log(u) / shape;
            }
        }

        var d = shape - 1.0 / 3.0;
        var c = (1.0 / 3.0) / Math.Sqrt(d);

        while (true)
        {
            var x = StandardNormalSampler.Sample(random);
            var t = c * x;

            if (t <= -1.0)
                continue;

            var logV = 3.0 * double.LogP1(t);
            var u = UniformSampler.NextOpenUnit(random);
            var x2 = x * x;

            if (u < 1.0 - 0.0331 * x2 * x2)
                return Math.Log(d) + logV;

            var correction = logV - double.ExpM1(logV);

            if (Math.Log(u) < 0.5 * x2 + d * correction)
                return Math.Log(d) + logV;
        }
    }
}