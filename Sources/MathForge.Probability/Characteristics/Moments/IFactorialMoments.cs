using System.Numerics;

namespace MathForge.Characteristics.Moments;

public interface IFactorialMoments<T> where T : IFloatingPointIeee754<T>
{
	public T FactorialMoment(int order);
}