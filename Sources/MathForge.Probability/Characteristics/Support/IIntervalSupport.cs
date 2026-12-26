using System.Numerics;
using MathForge.Intervals;

namespace MathForge.Characteristics.Support;

/// <summary>Describes the interval on which the distribution is supported.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface IIntervalSupport<T> : ISupport<T>, IBoundedSupport<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Gets the interval of possible outcomes.</summary>
	public Interval<T> Support { get; }

	T ILowerBoundedSupport<T>.Minimum => Support.Start;

	T IUpperBoundedSupport<T>.Maximum => Support.End;

	bool ISupport<T>.Contains(T value) => Support.Contains(value);
}