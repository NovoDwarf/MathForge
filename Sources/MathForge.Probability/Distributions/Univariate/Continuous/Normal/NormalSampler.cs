using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

/// <summary>Generates random samples from the normal distribution parameterized by mean and standard deviation.</summary>
public static class NormalSampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample<T>(IRandom random) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);

		return T.CreateSaturating(StandardNormalSampler.Sample(random));
	}

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample<T>(IRandom random, T mean, T standardDeviation) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNotFinite(mean);
		MathArgumentException.ThrowIfNotFinite(standardDeviation);
		MathArgumentException.ThrowIfNegativeOrZero(standardDeviation);

		return T.CreateSaturating(SampleCore(random, double.CreateChecked(mean), double.CreateChecked(standardDeviation)));
	}

	/// <summary>Fills the destination with random samples.</summary>
	public static void Fill<T>(IRandom random, Span<T> destination) where T : IFloatingPointIeee754<T>
	{
		Fill(random, destination, T.Zero, T.One);
	}

	/// <summary>Fills the destination with random samples.</summary>
	public static void Fill<T>(IRandom random, Span<T> destination, T mean, T standardDeviation) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNotFinite(mean);
		MathArgumentException.ThrowIfNotFinite(standardDeviation);
		MathArgumentException.ThrowIfNegativeOrZero(standardDeviation);

		var mu = double.CreateChecked(mean);
		var sigma = double.CreateChecked(standardDeviation);

		var i = 0;

		while (destination.Length - i >= 2)
		{
			var (first, second) = StandardNormalSampler.SamplePair<double>(random);

			destination[i++] = T.CreateSaturating(Math.FusedMultiplyAdd(sigma, first, mu));
			destination[i++] = T.CreateSaturating(Math.FusedMultiplyAdd(sigma, second, mu));
		}

		if (i < destination.Length)
		{
			destination[i] = T.CreateSaturating(SampleCore(random, mu, sigma));
		}
	}

	private static double SampleCore(IRandom random, double mean, double standardDeviation)
	{
		var z = StandardNormalSampler.Sample(random);
		return Math.FusedMultiplyAdd(standardDeviation, z, mean);
	}
}
