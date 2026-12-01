using System.Numerics;

namespace MathForge.Noises.Abstractions;

public interface INoise3D<T> where T : IFloatingPointIeee754<T>
{
	public T Sample(T x, T y, T z);
}