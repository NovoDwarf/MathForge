using System.Numerics;
using MathForge.Intervals;

namespace MathForge.Characteristics.Support;

public interface IDiscreteIntervalSupport<T> : ISupport<T>, IBoundedSupport<T> where T : IBinaryInteger<T>
{
	public DiscreteInterval<T> Support { get; }

	T ILowerBoundedSupport<T>.Minimum => Support.Start;

	T IUpperBoundedSupport<T>.Maximum => Support.End;

	bool ISupport<T>.Contains(T value) => Support.Contains(value);
}