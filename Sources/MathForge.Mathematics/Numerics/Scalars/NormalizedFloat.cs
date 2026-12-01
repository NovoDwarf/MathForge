using MathForge.Numerics.Exceptions;
using MathForge.LinearAlgebra.Vectors;
using Range = MathForge.LinearAlgebra.Vectors.Range;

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
		MathArgumentException.ThrowIfNotFinite(value);
		MathArgumentException.ThrowIfNotInRange(value, Range.New(0f, 1f, BoundType.Inclusive, BoundType.Inclusive));

		Value = value;
	}

	public static NormalizedFloat Zero => new(0f);
	public static NormalizedFloat One => new(1f);

	public static implicit operator NormalizedFloat(float value) => new(value);
	public static implicit operator float(NormalizedFloat value) => value.Value;
}
