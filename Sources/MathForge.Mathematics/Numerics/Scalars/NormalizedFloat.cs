using MathForge.Intervals;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerics.Scalars;

/// <summary>A finite single-precision value in the inclusive range [0, 1].</summary>
public readonly record struct NormalizedFloat
{
	/// <summary>Gets the normalized value.</summary>
	public float Value { get; }

	/// <summary>Creates a normalized value.</summary>
	/// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is not finite or is outside [0, 1].</exception>
	public NormalizedFloat(float value)
	{
		MathGuard.ThrowIfNotFinite(value);
		MathGuard.ThrowIfNotInRange(value, Interval.New(0f, 1f, BoundType.Inclusive, BoundType.Inclusive));

		Value = value;
	}

	/// <summary>Gets the lower endpoint of the normalized range.</summary>
	public static NormalizedFloat Zero => new(0f);
	
	/// <summary>Gets the upper endpoint of the normalized range.</summary>
	public static NormalizedFloat One => new(1f);

	/// <summary>Validates the input as a finite value between zero and one, inclusive.</summary>
	public static implicit operator NormalizedFloat(float value) => new(value);
	
	/// <summary>Returns the underlying floating-point channel value.</summary>
	public static implicit operator float(NormalizedFloat value) => value.Value;
}
