using System.Numerics;

namespace MathForge.Characteristics.Quantilies;

public interface IQuartiles<T> where T : IFloatingPointIeee754<T>
{
	public T FirstQuartile { get; }

	public T Median { get; }

	public T ThirdQuartile { get; }

	public T InterquartileRange => ThirdQuartile - FirstQuartile;
}