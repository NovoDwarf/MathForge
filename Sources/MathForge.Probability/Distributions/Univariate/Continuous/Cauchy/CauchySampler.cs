using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling;

namespace MathForge.Distributions.Univariate.Continuous.Cauchy;

/// <summary>Generates random samples from the Cauchy location-scale distribution.</summary>
public static class CauchySampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample<T>(IRandom random) where T : IFloatingPointIeee754<T>
		=> Sample(random, T.Zero, T.One);

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample<T>(IRandom random, T location, T scale) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);

		var p = UniformSampler.NextOpenUnit<T>(random);

		return StandardCauchyFunctions.Quantile(p, location, scale);
	}

	/// <summary>Fills the destination with random samples.</summary>
	public static void Fill<T>(IRandom random, Span<T> destination, T location, T scale) where T : IFloatingPointIeee754<T>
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

	/// <summary>Fills the destination with random samples.</summary>
	public static void Fill<T>(IRandom random, Span<T> destination) where T : IFloatingPointIeee754<T> 
		=> Fill(random, destination, T.Zero, T.One);
}
