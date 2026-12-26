using MathForge.LinearAlgebra.Vectors;

namespace MathForge.Physics.Mechanics;

/// <summary>An immutable particle state: position in meters and velocity in meters per second.</summary>
public readonly record struct KinematicState
{
    /// <summary>Pairs the current position with its velocity.</summary>
    /// <param name="position">Position in metres.</param>
    /// <param name="velocity">Velocity in metres per second.</param>
    public KinematicState(Double3 position, Double3 velocity)
    {
        PhysicsValidation.RequireFinite(position, nameof(position));
        PhysicsValidation.RequireFinite(velocity, nameof(velocity));

        Position = position;
        Velocity = velocity;
    }

    /// <summary>Gets the position of the minimum corner.</summary>
    public Double3 Position { get; }
    /// <summary>Gets the velocity vector in the simulation frame.</summary>
    public Double3 Velocity { get; }
}
