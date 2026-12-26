using MathForge.LinearAlgebra.Vectors;
using MathForge.Numerics;
using MathForge.Physics.Abstractions;
using MathForge.Physics.Quantities;

namespace MathForge.Physics.Mechanics.Forces;

/// <summary>A drag force proportional to velocity relative to the medium.</summary>
public sealed class LinearDragForce : IForceModel
{
    /// <summary>Creates a linear drag model for a medium moving at constant velocity.</summary>
    /// <param name="coefficient">Drag coefficient in kilograms per second; zero disables drag.</param>
    /// <param name="mediumVelocity">Constant medium velocity in meters per second.</param>
    public LinearDragForce(double coefficient, Double3 mediumVelocity = default)
    {
        PhysicsValidation.RequireNonNegative(coefficient, nameof(coefficient));
        PhysicsValidation.RequireFinite(mediumVelocity, nameof(mediumVelocity));
        Coefficient = coefficient;
        MediumVelocity = mediumVelocity;
    }

    /// <summary>Gets the proportionality factor between relative velocity and drag force.</summary>
    public double Coefficient { get; }
    /// <summary>Gets the velocity of the surrounding medium in the simulation frame.</summary>
    public Double3 MediumVelocity { get; }

    /// <summary>Returns the drag coefficient multiplied by the velocity of the medium relative to the particle.</summary>
    /// <param name="mass">Mass of the body in kilograms.</param>
    /// <param name="time">Simulation time in seconds.</param>
    /// <param name="state">Position and velocity at the start of the evaluation.</param>
    public Double3 CalculateForce(Mass mass, double time, KinematicState state)
    {
        PhysicsValidation.ValidateEvaluation(mass, time);

        if (NumericUtils.AreEqual(Coefficient, 0.0))
            return Double3.Zero;

        return PhysicsValidation.RequireFiniteResult((MediumVelocity - state.Velocity) * Coefficient);
    }
}
