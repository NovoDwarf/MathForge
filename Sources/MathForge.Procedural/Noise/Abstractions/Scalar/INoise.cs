using System.Numerics;

namespace MathForge.Noise.Abstractions.Scalar;

/// <summary>Identifies a spatial noise source.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public interface INoise<T> where T : IFloatingPointIeee754<T>;