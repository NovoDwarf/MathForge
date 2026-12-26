using System.Numerics;
using MathForge.Intervals;

namespace MathForge.Characteristics.Modality.Sets;

/// <summary>Represents a continuous interval of modes with configurable endpoint inclusion.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public sealed class IntervalModalSet<T> : IModalSet<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Creates a modal interval using the supplied boundary rules.</summary>
	public IntervalModalSet(Interval<T> interval)
	{
		Interval = interval;
	}

	/// <summary>Creates a modal interval using the supplied boundary rules.</summary>
	/// <param name="minimum">Lower bound of the modal interval.</param>
	/// <param name="maximum">Upper bound of the modal interval.</param>
	/// <param name="includeMinimum">Whether the lower endpoint is included.</param>
	/// <param name="includeMaximum">Whether the upper endpoint is included.</param>
	public IntervalModalSet(T minimum, T maximum, bool includeMinimum = true, bool includeMaximum = true) : this(new Interval<T>(minimum, maximum, includeMinimum ? BoundType.Inclusive : BoundType.Exclusive, includeMaximum ? BoundType.Inclusive : BoundType.Exclusive)) { }

	/// <summary>Gets the interval describing all modes.</summary>
	public Interval<T> Interval { get; }

	/// <summary>Gets the lower bound of the represented set.</summary>
	public T Minimum => Interval.Start;

	/// <summary>Gets the upper bound of the represented set.</summary>
	public T Maximum => Interval.End;

	/// <summary>Indicates whether the lower endpoint belongs to the modal set.</summary>
	public bool IncludeMinimum => Interval.StartType == BoundType.Inclusive;

	/// <summary>Indicates whether the upper endpoint belongs to the modal set.</summary>
	public bool IncludeMaximum => Interval.EndType == BoundType.Inclusive;

	/// <summary>Indicates whether the interval contains no modes.</summary>
	public bool IsEmpty => Interval.IsEmpty;

	/// <summary>Tests whether the supplied outcome belongs to the modal set.</summary>
	public bool Contains(T value) 
		=> Interval.Contains(value);
}