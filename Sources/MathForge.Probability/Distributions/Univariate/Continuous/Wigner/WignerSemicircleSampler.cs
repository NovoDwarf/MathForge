using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Wigner;

/// <summary>Generates random samples from the Wigner semicircle distribution centered at zero.</summary>
public static class WignerSemicircleSampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample<T>(IRandom random) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);

		var two = Numbers<T>.Two;

		while (true)
		{
			var x = two * random.NextFloatingPoint<T>() - T.One;
			var y = two * random.NextFloatingPoint<T>() - T.One;
			var squaredRadius = T.FusedMultiplyAdd(x, x, y * y);

			if (squaredRadius <= T.One)
				return x;
		}
	}

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample<T>(IRandom random, T radius) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(radius);
		MathArgumentException.ThrowIfNegativeOrZero(radius);

		return radius * Sample<T>(random);
	}

	/// <summary>Draws a sample using the polar method.</summary>
	public static T SamplePolar<T>(IRandom random) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);

		var u = random.NextFloatingPoint<T>();
		var v = random.NextFloatingPoint<T>();

		var radius = T.Sqrt(u);
		var angle = T.Tau * v;

		return radius * T.Cos(angle);
	}

	/// <summary>Draws a sample using the polar method.</summary>
	public static T SamplePolar<T>(IRandom random, T radius) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(radius);
		MathArgumentException.ThrowIfNegativeOrZero(radius);

		return radius * SamplePolar<T>(random);
	}
}
