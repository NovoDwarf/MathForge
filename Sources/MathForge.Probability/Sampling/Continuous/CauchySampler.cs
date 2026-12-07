using System.Numerics;
using MathForge.Functions;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Sampling.Continuous;

public static class CauchySampler
{
	public static T Sample<T>(IRandom random) where T : IFloatingPointIeee754<T>
	{
		return Sample(random, T.Zero, T.One);
	}

	public static T Sample<T>(IRandom random, T location, T scale)
		where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);

		var p = UniformSampler.NextOpenUnit<T>(random);

		return StandardCauchyFunctions.Quantile(p, location, scale);
	}

	public static void Fill<T>(IRandom random, Span<T> destination, T location, T scale)
		where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);
		MathArgumentException.ThrowIfNotFinite(location);
		MathArgumentException.ThrowIfNotFinite(scale);
		MathArgumentException.ThrowIfNegativeOrZero(scale);

		for (var i = 0; i < destination.Length; i++)
		{
			var p = UniformSampler.NextOpenUnit<T>(random);

			destination[i] = StandardCauchyFunctions.Quantile(p, location, scale);
		}
	}

	public static void Fill<T>(IRandom random, Span<T> destination) where T : IFloatingPointIeee754<T>
	{
		Fill(random, destination, T.Zero, T.One);
	}
}