using MathForge.LinearAlgebra.Vectors;
using MathForge.Physics.Abstractions;
using MathForge.Physics.Mechanics.Forces;
using MathForge.Physics.Quantities;
using MathForge.Numerics.Exceptions;

namespace MathForge.Physics.Mechanics;

/// <summary>Immutable mass and force configuration for a material point. State is owned by the caller.</summary>
public sealed class Particle
{
    private readonly IForceModel[] _forces;

    /// <summary>Associates a mass with the forces acting on it.</summary>
    /// <param name="mass">Mass of the body in kilograms.</param>
    /// <param name="forces">Force models contributing to the net force.</param>
    public Particle(Mass mass, params IForceModel[] forces)
    {
        MathGuard.ThrowIfNull(forces);
        PhysicsValidation.RequirePositive(mass.Kilograms, nameof(mass));

        _forces = (IForceModel[])forces.Clone();

        MathGuard.ThrowIfAnyNull(_forces, nameof(forces), "Force models cannot contain null elements.");

        Mass = mass;
    }

    /// <summary>Gets the mass used to convert net force to acceleration.</summary>
    public Mass Mass { get; }

    /// <summary>Returns the force vector at the supplied time and state.</summary>
    /// <param name="time">Simulation time in seconds.</param>
    /// <param name="state">Position and velocity at the start of the evaluation.</param>
    public Double3 CalculateForce(double time, KinematicState state)
    {
        PhysicsValidation.RequireFinite(time, nameof(time));
        
        var total = Double3.Zero;

        foreach (var force in _forces)
            total += PhysicsValidation.RequireFiniteResult(force.CalculateForce(Mass, time, state));

        return PhysicsValidation.RequireFiniteResult(total);
    }

    /// <summary>Returns the net force divided by the particle mass.</summary>
    /// <param name="time">Simulation time in seconds.</param>
    /// <param name="state">Position and velocity at the start of the evaluation.</param>
    public Double3 CalculateAcceleration(double time, KinematicState state)
        => PhysicsValidation.RequireFiniteResult(CalculateForce(time, state) / Mass.Kilograms);
}
