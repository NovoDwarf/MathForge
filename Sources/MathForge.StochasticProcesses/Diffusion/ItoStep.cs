using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.StochasticProcesses.Diffusion;

/// <summary>
/// Scalar Itô steps using coefficients at the start and an explicit Wiener increment.
/// </summary>
public static class ItoStep
{
    /// <summary>
    /// Advances by drift times elapsed time plus diffusion times the Wiener increment.
    /// </summary>
    public static double EulerMaruyama(double current, double elapsed, double increment, double drift, double diffusion)
    {
        MathGuard.ThrowIfNotFinite(current);
        MathGuard.ThrowIfNotFinite(elapsed);
        MathGuard.ThrowIfNotFinite(drift);
        MathGuard.ThrowIfNotFinite(increment);
        MathGuard.ThrowIfNotFinite(diffusion);

        MathGuard.ThrowIfNegative(elapsed);
        MathGuard.ThrowIfTrue(NumericUtils.AreEqual(elapsed, 0) && !NumericUtils.AreEqual(increment, 0), nameof(increment));
     
        return Math.FusedMultiplyAdd(diffusion, increment, Math.FusedMultiplyAdd(drift, elapsed, current));
    }

    /// <summary>
    /// Adds the Milstein correction using the spatial derivative of the diffusion coefficient.
    /// </summary>
    public static double Milstein(double current, double elapsed, double increment, double drift, double diffusion, double diffusionDerivative)
    {
        MathGuard.ThrowIfNotFinite(diffusionDerivative);
        
        var next = EulerMaruyama(current, elapsed, increment, drift, diffusion);
       
        if (NumericUtils.AreEqual(diffusionDerivative, 0) || NumericUtils.AreEqual(diffusion, 0) || NumericUtils.AreEqual(elapsed, 0))
            return next;

        return next + 0.5 * diffusion * diffusionDerivative * Math.FusedMultiplyAdd(increment, increment, -elapsed);
    }
}
