using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Measurements.Conversions;

/// <summary>Applies a scale and an offset to convert values to canonical units.</summary>
/// <typeparam name="T">Numeric representation of the measured values.</typeparam>
public sealed class AffineConversion<T> : IUnitConversion<T> where T : INumber<T>
{
	/// <summary>Sets the nonzero multiplier and the offset added after scaling.</summary>
	public AffineConversion(T factor, T offset)
	{
		MathGuard.ThrowIfNotFinite(factor);
		MathGuard.ThrowIfNotFinite(offset);
		MathGuard.ThrowIfZero(factor);
	
		Factor = factor;
		Offset = offset;
	}

	/// <summary>Gets the multiplier applied before any canonical offset.</summary>
	public T Factor { get; }

	/// <summary>Returns the point translated by the supplied coordinate deltas.</summary>
	public T Offset { get; }

	/// <summary>Converts a value expressed in this unit to the canonical unit.</summary>
	public T ToCanonical(T value) => value * Factor + Offset;

	/// <summary>Converts a canonical value back to this unit.</summary>
	public T FromCanonical(T value) => (value - Offset) / Factor;
}