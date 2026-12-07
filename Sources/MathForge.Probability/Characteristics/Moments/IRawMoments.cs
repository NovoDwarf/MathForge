using System.Numerics;

namespace MathForge.Characteristics.Moments;

public interface IRawMoments<T> where T : IFloatingPointIeee754<T>
{
	public T RawMoment(int order);
}