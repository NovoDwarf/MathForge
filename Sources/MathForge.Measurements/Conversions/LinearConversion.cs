using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Measurements.Conversions;

/// <summary>Scales values by a fixed factor to obtain canonical units.</summary>
/// <typeparam name="T">Numeric representation of the measured values.</typeparam>
public sealed class LinearConversion<T> : IUnitConversion<T> where T : INumber<T>
{
	/// <summary>Sets the nonzero multiplier used to convert to canonical units.</summary>
	public LinearConversion(T factor)
	{
		MathGuard.ThrowIfNotFinite(factor);
		MathGuard.ThrowIfZero(factor);

        Factor = factor;
	}

	/// <summary>Gets the multiplier applied before any canonical offset.</summary>
	public T Factor { get; }

	/// <summary>Converts a value expressed in this unit to the canonical unit.</summary>
	public T ToCanonical(T value) => value * Factor;

	/// <summary>Converts a canonical value back to this unit.</summary>
	public T FromCanonical(T value) => value / Factor;
}