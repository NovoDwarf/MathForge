using MathForge.Physics.Quantities;

namespace MathForge.Physics.Abstractions;

/// <summary>Advances a state over a finite positive step, starting at the supplied time in seconds.</summary>
/// <remarks>The integrator owns the equations to evaluate; the caller owns state and simulation time.</remarks>
public interface IIntegrator<TState>
{
    /// <summary>Advances the supplied state from the given time by one integration step.</summary>
    /// <param name="state">Position and velocity at the start of the evaluation.</param>
    /// <param name="time">Simulation time in seconds.</param>
    /// <param name="step">Duration of the integration step.</param>
    TState Integrate(TState state, double time, Duration step);
}
