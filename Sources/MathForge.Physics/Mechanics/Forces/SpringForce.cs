using MathForge.LinearAlgebra.Vectors;
using MathForge.Numerics;
using MathForge.Physics.Abstractions;
using MathForge.Physics.Quantities;

namespace MathForge.Physics.Mechanics.Forces;

/// <summary>A Hooke spring with a fixed anchor and zero rest length.</summary>
public sealed class SpringForce : IForceModel
{
    /// <summary>Creates a zero-rest-length spring attached to a fixed point.</summary>
    /// <param name="stiffness">Spring stiffness in newtons per meter; zero disables the spring.</param>
    /// <param name="anchor">Fixed anchor position in meters.</param>
    public SpringForce(double stiffness, Double3 anchor = default)
    {
        PhysicsValidation.RequireNonNegative(stiffness, nameof(stiffness));
        PhysicsValidation.RequireFinite(anchor, nameof(anchor));
        Stiffness = stiffness;
        Anchor = anchor;
    }

    /// <summary>Gets the restoring force per unit displacement from the anchor.</summary>
    public double Stiffness { get; }
    /// <summary>Gets the position at which the spring exerts no force.</summary>
    public Double3 Anchor { get; }

    /// <summary>Returns stiffness multiplied by the displacement from the particle to the anchor.</summary>
    /// <param name="mass">Mass of the body in kilograms.</param>
    /// <param name="time">Simulation time in seconds.</param>
    /// <param name="state">Position and velocity at the start of the evaluation.</param>
    public Double3 CalculateForce(Mass mass, double time, KinematicState state)
    {
        PhysicsValidation.ValidateEvaluation(mass, time);

        if (NumericUtils.AreEqual(Stiffness, 0.0))
            return Double3.Zero;

        return PhysicsValidation.RequireFiniteResult((Anchor - state.Position) * Stiffness);
    }
}
