using System.Numerics;
using MathForge.Distributions.Univariate.Continuous.Normal;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.StochasticProcesses.Diffusion;

/// <summary>
/// Exact single-step transitions for constant parameters.
/// </summary>
public static class DiffusionStep
{
    /// <summary>
    /// Advances standard Brownian motion.
    /// </summary>
    public static T Wiener<T>(IRandom random, T current, T elapsed) where T : IFloatingPointIeee754<T>
    {
        Validate(random, current, elapsed, T.One);
        
        return NumericUtils.AreEqual(elapsed, T.Zero) 
            ? current 
            : current + T.Sqrt(elapsed) * NormalSampler<T>.Sample(random);
    }

    /// <summary>
    /// Advances a nonnegative process with proportional drift and noise.
    /// </summary>
    public static T GeometricBrownianMotion<T>(IRandom random, T current, T elapsed, T drift, T volatility) where T : IFloatingPointIeee754<T>
    {
        Validate(random, current, elapsed, volatility);
       
        MathGuard.ThrowIfNegative(current);
        MathGuard.ThrowIfNotFinite(drift);

        if (NumericUtils.AreEqual(elapsed, T.Zero) || NumericUtils.AreEqual(current, T.Zero))
            return current;

        var exponent = (drift - volatility * volatility / (T.One + T.One)) * elapsed;
        
        if (NumericUtils.GreaterThan(volatility, T.Zero))
            exponent += volatility * T.Sqrt(elapsed) * NormalSampler<T>.Sample(random);

        return current * T.Exp(exponent);
    }

    /// <summary>
    /// Advances a mean-reverting process with nonnegative speed and volatility.
    /// </summary>
    public static T OrnsteinUhlenbeck<T>(IRandom random, T current, T elapsed, T mean, T speed, T volatility) where T : IFloatingPointIeee754<T>
    {
        Validate(random, current, elapsed, volatility);

        MathGuard.ThrowIfNotFinite(mean);
        MathGuard.ThrowIfNotNonNegativeFinite(speed);

        if (NumericUtils.AreEqual(elapsed, T.Zero))
            return current;

        var decay = speed * elapsed;
        var expected = T.Lerp(current, mean, -T.ExpM1(-decay));
        if (NumericUtils.AreEqual(volatility, T.Zero))
            return expected;

        var twiceSpeed = speed + speed;
        var varianceTime = NumericUtils.AreEqual(decay, T.Zero) ? elapsed : -T.ExpM1(-decay - decay) / twiceSpeed;
        return expected + volatility * T.Sqrt(varianceTime) * NormalSampler<T>.Sample(random);
    }

    private static void Validate<T>(IRandom random, T current, T elapsed, T volatility) where T : IFloatingPointIeee754<T>
    {
        MathGuard.ThrowIfNull(random);

        MathGuard.ThrowIfNotFinite(current);
        MathGuard.ThrowIfNotNonNegativeFinite(elapsed);
        MathGuard.ThrowIfNotNonNegativeFinite(volatility);
    }
}
