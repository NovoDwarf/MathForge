using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling;

namespace MathForge.Distributions.Univariate.Continuous.Gamma;

/// <summary>Generates random samples from an exponential waiting time parameterized by rate.</summary>
public static class ExponentialSampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample<T>(IRandom random) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);
		return SampleCore<T>(random);
	}

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample<T>(IRandom random, T rate) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNotFinite(rate);
		MathArgumentException.ThrowIfNegativeOrZero(rate);

		return SampleCore<T>(random) / rate;
	}

	/// <summary>Fills the destination with random samples.</summary>
	public static void Fill<T>(IRandom random, Span<T> destination) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);

		for (var i = 0; i < destination.Length; i++)
			destination[i] = SampleCore<T>(random);
	}

	/// <summary>Fills the destination with random samples.</summary>
	public static void Fill<T>(IRandom random, Span<T> destination, T rate) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNotFinite(rate);
		MathArgumentException.ThrowIfNegativeOrZero(rate);

		for (var i = 0; i < destination.Length; i++)
			destination[i] = SampleCore<T>(random) / rate;
	}

	private static T SampleCore<T>(IRandom random) where T : IFloatingPointIeee754<T>
	{
		var u = UniformSampler.NextOpenUnit<T>(random);
		return -T.Log(u);
	}
}
