using System.Numerics;

namespace MathForge.Noise.Abstractions.Scalar;

public interface INoise3D<T> : INoise<T>
	where T : IFloatingPointIeee754<T>
{
	public T Sample(T x, T y, T z);
}