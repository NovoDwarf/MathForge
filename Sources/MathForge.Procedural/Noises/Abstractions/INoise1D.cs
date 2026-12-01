using System.Numerics;

namespace MathForge.Noises.Abstractions;

public interface INoise1D<T> where T : IFloatingPointIeee754<T>
{
	public T Sample(T x);
}
