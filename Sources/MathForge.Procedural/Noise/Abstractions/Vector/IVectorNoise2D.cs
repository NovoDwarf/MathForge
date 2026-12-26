using System.Numerics;

namespace MathForge.Noise.Abstractions.Vector;

/// <summary>Identifies a noise source with vector-valued output.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public interface IVectorNoise<T> where T : IFloatingPointIeee754<T>;

/// <summary>Defines vector noise sampling in 2D space.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public interface IVectorNoise2D<T> : IVectorNoise<T>
	where T : IFloatingPointIeee754<T>
{
	/// <summary>Evaluates the vector field at the supplied 2D coordinates.</summary>
	public (T X, T Y) Sample(T x, T y);
}

/// <summary>Defines vector noise sampling in 3D space.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public interface IVectorNoise3D<T> : IVectorNoise<T>
	where T : IFloatingPointIeee754<T>
{
	/// <summary>Evaluates the vector field at the supplied 3D coordinates.</summary>
	public (T X, T Y, T Z) Sample(T x, T y, T z);
}