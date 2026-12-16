using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

/// <summary>Generates random samples from the normal distribution parameterized by mean and standard deviation.</summary>
public static class NormalSampler<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample(IRandom random)
	{
		ArgumentNullException.ThrowIfNull(random);
		return StandardNormalSampler<T>.Sample(random);
	}

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample(IRandom random, T mean, T standardDeviation)
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNotFinite(mean);
		MathArgumentException.ThrowIfNotFinite(standardDeviation);
		MathArgumentException.ThrowIfNegativeOrZero(standardDeviation);

		return SampleCore(random, mean, standardDeviation);
	}

	/// <summary>Fills the destination with random samples.</summary>
	public static void Fill(IRandom random, Span<T> destination) 
		=> Fill(random, destination, T.Zero, T.One);

	/// <summary>Fills the destination with random samples.</summary>
	public static void Fill(IRandom random, Span<T> destination, T mean, T standardDeviation)
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNotFinite(mean);
		MathArgumentException.ThrowIfNotFinite(standardDeviation);
		MathArgumentException.ThrowIfNegativeOrZero(standardDeviation);

		var mu = mean;
		var sigma = standardDeviation;

		var i = 0;

		while (destination.Length - i >= 2)
		{
			var (first, second) = StandardNormalSampler<T>.SamplePair(random);

			destination[i++] = T.FusedMultiplyAdd(sigma, first, mu);
			destination[i++] = T.FusedMultiplyAdd(sigma, second, mu);
		}

		if (i < destination.Length)
			destination[i] = SampleCore(random, mu, sigma);
	}

	private static T SampleCore(IRandom random, T mean, T standardDeviation)
	{
		var z = StandardNormalSampler<T>.Sample(random);
		return T.FusedMultiplyAdd(standardDeviation, z, mean);
	}
}
