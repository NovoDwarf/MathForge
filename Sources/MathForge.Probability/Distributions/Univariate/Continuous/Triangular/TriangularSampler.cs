using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Triangular;

/// <summary>Generates random samples from the triangular distribution specified by two endpoints and a mode.</summary>
public static class TriangularSampler
{
	// Standard symmetric triangular distribution.
	// Support: [0, 1], Mode: 0.5.
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample<T>(IRandom random) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);

		var u = random.NextFloatingPoint<T>();
		var v = random.NextFloatingPoint<T>();

		return u * Fractions<T>.Half + v * Fractions<T>.Half;
	}

	// Standard triangular distribution.
	// Support: [0, 1], Mode: mode.
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample<T>(IRandom random, T mode) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNotProbability(mode);

		var u = random.NextFloatingPoint<T>();
		return u < mode
			? T.Sqrt(u) * T.Sqrt(mode)
			: T.One - T.Sqrt(T.One - u) * T.Sqrt(T.One - mode);
	}

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample<T>(IRandom random, T minimum, T maximum, T mode)
		where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(minimum);

		MathArgumentException.ThrowIfNotFinite(maximum);
		MathArgumentException.ThrowIfLessThanOrEqual(maximum, minimum);

		MathArgumentException.ThrowIfNotFinite(mode);
		MathArgumentException.ThrowIfLessThan(mode, minimum);
		MathArgumentException.ThrowIfGreaterThan(mode, maximum);

		var width = maximum - minimum;
		var normalizedMode = T.IsFinite(width)
			? (mode - minimum) / width
			: (mode * Fractions<T>.Half - minimum * Fractions<T>.Half) / (maximum * Fractions<T>.Half - minimum * Fractions<T>.Half);

		var sample = Sample(random, normalizedMode);

		return T.Lerp(minimum, maximum, sample);
	}
}
