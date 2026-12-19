using System.Numerics;

namespace MathForge.Characteristics.Moments;

public interface ICentralMoments<T> where T : IFloatingPointIeee754<T>
{
	public T CentralMoment(int order);
}