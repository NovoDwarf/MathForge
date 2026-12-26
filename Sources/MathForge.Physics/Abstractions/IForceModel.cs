using MathForge.LinearAlgebra.Vectors;
using MathForge.Physics.Mechanics;
using MathForge.Physics.Quantities;

namespace MathForge.Physics.Abstractions;

/// <summary>Evaluates force in newtons for the given particle mass, time in seconds, and state.</summary>
/// <remarks>Models should be deterministic and must not mutate external simulation state.</remarks>
public interface IForceModel
{
    /// <summary>Returns the force vector at the supplied time and state.</summary>
    /// <param name="mass">Mass of the body in kilograms.</param>
    /// <param name="time">Simulation time in seconds.</param>
    /// <param name="state">Position and velocity at the start of the evaluation.</param>
    Double3 CalculateForce(Mass mass, double time, KinematicState state);
}
