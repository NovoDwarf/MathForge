using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Summation;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Gamma;

/// <summary>Generates random samples from the waiting time for a fixed number of events in a Poisson process.</summary>
public static class ErlangSampler<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample(IRandom random, int shape)
		=> Sample(random, shape, T.One);

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample(IRandom random, int shape, T rate)
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNegativeOrZero(shape);
		MathArgumentException.ThrowIfNotFinite(rate);
		MathArgumentException.ThrowIfNegativeOrZero(rate);

		if (shape == 1)
			return ExponentialSampler.Sample(random, rate);

		var logRate = T.Log(rate);

		return SampleCore(random, shape, logRate);
	}

	/// <summary>Fills the destination with random samples.</summary>
	public static void Fill(IRandom random, Span<T> destination, int shape)
		=> Fill(random, destination, shape, T.One);

	/// <summary>Fills the destination with random samples.</summary>
	public static void Fill(IRandom random, Span<T> destination, int shape, T rate)
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNegativeOrZero(shape);
		MathArgumentException.ThrowIfNotFinite(rate);
		MathArgumentException.ThrowIfNegativeOrZero(rate);

		if (shape == 1)
		{
			ExponentialSampler.Fill(random, destination, rate);
			return;
		}

		var logRate = T.Log(rate);

		for (var i = 0; i < destination.Length; i++)
			destination[i] = SampleCore(random, shape, logRate);
	}

	/// <summary>Generates a sample by summing independent draws.</summary>
	public static T SampleBySummation(IRandom random, int shape, T rate)
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNegativeOrZero(shape);
		MathArgumentException.ThrowIfNotFinite(rate);
		MathArgumentException.ThrowIfNegativeOrZero(rate);

		var sum = new CompensatedSum<T>();

		for (var i = 0; i < shape; i++)
			sum.Add(ExponentialSampler.Sample<T>(random));

		return sum.Value / rate;
	}

	private static T SampleCore(IRandom random, int shape, T logRate)
	{
		var logSample = GammaSampler<T>.SampleLog(random, T.CreateChecked(shape));
		return T.Exp(logSample - logRate);
	}
}
