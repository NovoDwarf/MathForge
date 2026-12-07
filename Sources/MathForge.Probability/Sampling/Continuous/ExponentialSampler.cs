using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Sampling.Continuous;

public static class ExponentialSampler
{
	public static T Sample<T>(IRandom random) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);

		return SampleCore<T>(random);
	}

	public static T Sample<T>(IRandom random, T rate) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNotFinite(rate);
		MathArgumentException.ThrowIfNegativeOrZero(rate);

		return SampleCore<T>(random) / rate;
	}

	public static void Fill<T>(IRandom random, Span<T> destination) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);

		for (var i = 0; i < destination.Length; i++)
		{
			destination[i] = SampleCore<T>(random);
		}
	}

	public static void Fill<T>(IRandom random, Span<T> destination, T rate) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNotFinite(rate);
		MathArgumentException.ThrowIfNegativeOrZero(rate);

		for (var i = 0; i < destination.Length; i++)
		{
			destination[i] = SampleCore<T>(random) / rate;
		}
	}

	private static T SampleCore<T>(IRandom random) where T : IFloatingPointIeee754<T>
	{
		var u = UniformSampler.NextOpenUnit<T>(random);

		return -T.Log(u);
	}
}