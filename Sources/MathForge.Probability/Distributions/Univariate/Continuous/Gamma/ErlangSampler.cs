using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Summation;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Gamma;

/// <summary>Generates random samples from the waiting time for a fixed number of events in a Poisson process.</summary>
public static class ErlangSampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample<T>(IRandom random, int shape) where T : IFloatingPointIeee754<T>
		=> Sample(random, shape, T.One);

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample<T>(IRandom random, int shape, T rate)
		where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNegativeOrZero(shape);
		MathArgumentException.ThrowIfNotFinite(rate);
		MathArgumentException.ThrowIfNegativeOrZero(rate);

		if (shape == 1)
			return ExponentialSampler.Sample(random, rate);

		var logRate = Math.Log(double.CreateChecked(rate));

		return T.CreateSaturating(SampleCore(random, shape, logRate));
	}

	/// <summary>Fills the destination with random samples.</summary>
	public static void Fill<T>(IRandom random, Span<T> destination, int shape) where T : IFloatingPointIeee754<T> 
		=> Fill(random, destination, shape, T.One);

	/// <summary>Fills the destination with random samples.</summary>
	public static void Fill<T>(IRandom random, Span<T> destination, int shape, T rate) where T : IFloatingPointIeee754<T>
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

		var logRate = Math.Log(double.CreateChecked(rate));

		for (var i = 0; i < destination.Length; i++)
			destination[i] = T.CreateSaturating(SampleCore(random, shape, logRate));
	}

	/// <summary>Generates a sample by summing independent draws.</summary>
	public static T SampleBySummation<T>(IRandom random, int shape, T rate) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNegativeOrZero(shape);
		MathArgumentException.ThrowIfNotFinite(rate);
		MathArgumentException.ThrowIfNegativeOrZero(rate);

		var sum = new CompensatedSum<double>();

		for (var i = 0; i < shape; i++)
			sum.Add(ExponentialSampler.Sample<double>(random));

		return T.CreateSaturating(sum.Value / double.CreateChecked(rate));
	}

	private static double SampleCore(IRandom random, int shape, double logRate)
	{
		var logSample = GammaSampler.SampleLog(random, (double)shape);

		return Math.Exp(logSample - logRate);
	}
}
