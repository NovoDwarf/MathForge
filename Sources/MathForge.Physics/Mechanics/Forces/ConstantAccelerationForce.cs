using MathForge.LinearAlgebra.Vectors;
using MathForge.Physics.Abstractions;
using MathForge.Physics.Quantities;

namespace MathForge.Physics.Mechanics.Forces;

/// <summary>A spatially uniform, constant acceleration field in meters per second squared.</summary>
public sealed class ConstantAccelerationForce : IForceModel
{
    /// <summary>Sets the acceleration used to compute force from mass.</summary>
    /// <param name="acceleration">Constant acceleration in metres per second squared.</param>
    public ConstantAccelerationForce(Double3 acceleration)
    {
        PhysicsValidation.RequireFinite(acceleration, nameof(acceleration));

        Acceleration = acceleration;
    }

    /// <summary>Gets the constant acceleration applied to the body.</summary>
    public Double3 Acceleration { get; }

    /// <summary>Returns the particle mass multiplied by the configured acceleration.</summary>
    /// <param name="mass">Mass of the body in kilograms.</param>
    /// <param name="time">Simulation time in seconds.</param>
    /// <param name="state">Position and velocity at the start of the evaluation.</param>
    public Double3 CalculateForce(Mass mass, double time, KinematicState state)
    {
        PhysicsValidation.ValidateEvaluation(mass, time);

        return PhysicsValidation.RequireFiniteResult(Acceleration * mass.Kilograms);
    }
}
