using System.Numerics;
using MathForge.Intervals;
using MathForge.LinearAlgebra.Vectors;

namespace MathForge.Characteristics.Modality.Sets;

public sealed class IntervalModalSet<T> : IModalSet<T> where T : IFloatingPointIeee754<T>
{
	public IntervalModalSet(Interval<T> interval)
	{
		Interval = interval;
	}

	public IntervalModalSet(T minimum, T maximum, bool includeMinimum = true, bool includeMaximum = true) : this(new Interval<T>(minimum, maximum, includeMinimum ? BoundType.Inclusive : BoundType.Exclusive, includeMaximum ? BoundType.Inclusive : BoundType.Exclusive))
	{ }

	public Interval<T> Interval { get; }

	public T Minimum => Interval.Start;

	public T Maximum => Interval.End;

	public bool IncludeMinimum => Interval.StartType == BoundType.Inclusive;

	public bool IncludeMaximum => Interval.EndType == BoundType.Inclusive;

	public bool IsEmpty => Interval.IsEmpty;

	public bool Contains(T value)
	{
		return Interval.Contains(value);
	}
}