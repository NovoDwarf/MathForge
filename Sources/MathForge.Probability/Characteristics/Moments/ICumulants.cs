using System.Numerics;

namespace MathForge.Characteristics.Moments;

public interface ICumulants<T> where T : IFloatingPointIeee754<T>
{
	public T Cumulant(int order);
}