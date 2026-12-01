using System.Numerics;

namespace MathForge.Noises.Abstractions;

public interface INoise4D<T> where T : IFloatingPointIeee754<T>
{
	public T Sample(T x, T y, T z, T w);
}