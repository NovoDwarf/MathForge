using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Measurements.Conversions;

public sealed class LinearConversion<T> : IUnitConversion<T> where T : INumber<T>
{
	public LinearConversion(T factor)
	{
		MathGuard.ThrowIfNotFinite(factor);
		MathGuard.ThrowIfZero(factor);

        Factor = factor;
	}

	public T Factor { get; }

	public T ToCanonical(T value) => value * Factor;

	public T FromCanonical(T value) => value / Factor;
}