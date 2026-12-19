using System.Numerics;

namespace MathForge.Measurements.Conversions;

public sealed class LinearConversion<T> : IUnitConversion<T> where T : INumber<T>
{
	public LinearConversion(T factor)
	{
        if (!T.IsFinite(factor) || T.IsZero(factor))
        {
            throw new ArgumentOutOfRangeException(nameof(factor), "The conversion factor must be finite and nonzero.");
        }

		Factor = factor;
	}

	public T Factor { get; }

	public T ToCanonical(T value) => value * Factor;

	public T FromCanonical(T value) => value / Factor;
}