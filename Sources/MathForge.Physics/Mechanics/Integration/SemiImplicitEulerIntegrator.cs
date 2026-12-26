using MathForge.Physics.Abstractions;
using MathForge.Physics.Quantities;
using MathForge.Numerics.Exceptions;

namespace MathForge.Physics.Mechanics.Integration;

/// <summary>A first-order semi-implicit Euler integrator: velocity is advanced before position.</summary>
public sealed class SemiImplicitEulerIntegrator : IIntegrator<KinematicState>
{
    private readonly Particle _particle;

    /// <summary>Uses the particle and its force models to advance motion.</summary>
    /// <param name="particle">Particle providing the mass and force models.</param>
    public SemiImplicitEulerIntegrator(Particle particle)
    {
        MathGuard.ThrowIfNull(particle);
        _particle = particle;
    }

    /// <summary>Updates velocity from the current acceleration before updating position with the new velocity.</summary>
    /// <param name="state">Position and velocity at the start of the evaluation.</param>
    /// <param name="time">Simulation time in seconds.</param>
    /// <param name="step">Duration of the integration step.</param>
    public KinematicState Integrate(KinematicState state, double time, Duration step)
    {
        PhysicsValidation.RequireFinite(time, nameof(time));
        PhysicsValidation.RequirePositive(step.Seconds, nameof(step));

        var endTime = time + step.Seconds;

        MathGuard.ThrowIfNotFinite(endTime, MathGuardExceptionKind.OutOfRange, nameof(step), "The step must advance finite simulation time.");
        MathGuard.ThrowIfLessThanOrEqual(endTime, time, MathGuardExceptionKind.OutOfRange, nameof(step), "The step must advance finite simulation time.");

        var acceleration = _particle.CalculateAcceleration(time, state);
        var velocity = PhysicsValidation.RequireFiniteResult(state.Velocity + acceleration * step.Seconds);
        var position = PhysicsValidation.RequireFiniteResult(state.Position + velocity * step.Seconds);

        return new KinematicState(position, velocity);
    }
}
