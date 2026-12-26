using System.Numerics;

namespace MathForge.Noise.Abstractions.Scalar;

/// <summary>Defines scalar noise sampling in 4D space.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public interface INoise4D<T> : INoise<T>
	where T : IFloatingPointIeee754<T>
{
	/// <summary>Evaluates the noise field at the supplied 4D coordinates.</summary>
	public T Sample(T x, T y, T z, T w);
}