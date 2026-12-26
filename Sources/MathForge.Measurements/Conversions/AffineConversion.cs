using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Measurements.Conversions;

public sealed class AffineConversion<T> : IUnitConversion<T> where T : INumber<T>
{
	public AffineConversion(T factor, T offset)
	{
		MathGuard.ThrowIfNotFinite(factor);
		MathGuard.ThrowIfNotFinite(offset);
		MathGuard.ThrowIfZero(factor);
	
		Factor = factor;
		Offset = offset;
	}

	public T Factor { get; }

	public T Offset { get; }

	public T ToCanonical(T value) => value * Factor + Offset;

	public T FromCanonical(T value) => (value - Offset) / Factor;
}