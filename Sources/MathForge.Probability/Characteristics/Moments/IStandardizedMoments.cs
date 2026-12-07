using System.Numerics;

namespace MathForge.Characteristics.Moments;

public interface IStandardizedMoments<T> where T : IFloatingPointIeee754<T>
{
	public T StandardizedMoment(int order);
}