using System.Numerics;

namespace MathForge.Signals;

public interface ISignal<T> where T : IFloatingPointIeee754<T>
{
	public T Sample(T time);
}