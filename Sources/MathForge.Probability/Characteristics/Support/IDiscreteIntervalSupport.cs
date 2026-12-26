using System.Numerics;
using MathForge.Intervals;

namespace MathForge.Characteristics.Support;

/// <summary>Describes integer-valued support using a discrete interval.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface IDiscreteIntervalSupport<T> : ISupport<T>, IBoundedSupport<T> where T : IBinaryInteger<T>
{
	/// <summary>Gets the interval of possible outcomes.</summary>
	public DiscreteInterval<T> Support { get; }

	T ILowerBoundedSupport<T>.Minimum => Support.Start;

	T IUpperBoundedSupport<T>.Maximum => Support.End;

	bool ISupport<T>.Contains(T value) => Support.Contains(value);
}