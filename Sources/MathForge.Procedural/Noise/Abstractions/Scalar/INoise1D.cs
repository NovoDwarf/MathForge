using System.Numerics;

namespace MathForge.Noise.Abstractions.Scalar;

/// <summary>Defines scalar noise sampling in 1D space.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public interface INoise1D<T> : INoise<T>
	where T : IFloatingPointIeee754<T>
{
	/// <summary>Evaluates the noise field at the supplied 1D coordinates.</summary>
	public T Sample(T x);
}
