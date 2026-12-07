using System.Numerics;

namespace MathForge.Characteristics.Dispersion;

public interface IMedianAbsoluteDeviation<T> where T : IFloatingPointIeee754<T>
{
	public T MedianAbsoluteDeviation { get; }
}