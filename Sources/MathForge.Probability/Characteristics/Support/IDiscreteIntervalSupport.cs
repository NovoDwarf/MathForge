using System.Numerics;

namespace MathForge.Characteristics.Support;

public interface IDiscreteIntervalSupport<T> : ISupport<T>, IBoundedSupport<T> where T : IBinaryInteger<T>
{
	public DiscreteInterval<T> Support { get; }

	T ILowerBoundedSupport<T>.Minimum => Support.Minimum;

	T IUpperBoundedSupport<T>.Maximum => Support.Maximum;

	bool ISupport<T>.Contains(T value) => Support.Contains(value);
}