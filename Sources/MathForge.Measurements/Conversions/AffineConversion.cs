using System.Numerics;

namespace MathForge.Measurements.Conversions;

public sealed class AffineConversion<T> : IUnitConversion<T> where T : INumber<T>
{
	public AffineConversion(T factor, T offset)
	{
        if (!T.IsFinite(factor) || T.IsZero(factor))
            throw new ArgumentOutOfRangeException(nameof(factor), "The conversion factor must be finite and nonzero.");

        if (!T.IsFinite(offset))
            throw new ArgumentOutOfRangeException(nameof(offset), "The conversion offset must be finite.");

		Factor = factor;
		Offset = offset;
	}

	public T Factor { get; }

	public T Offset { get; }

	public T ToCanonical(T value) => value * Factor + Offset;

	public T FromCanonical(T value) => (value - Offset) / Factor;
}