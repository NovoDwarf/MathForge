using System.Numerics;
using MathForge.Distributions.Univariate.Continuous.Normal;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling;

namespace MathForge.Distributions.Univariate.Continuous.Gamma;

/// <summary>Generates random samples from the gamma distribution parameterized by shape and scale.</summary>
public static class GammaSampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample<T>(IRandom random, T shape) where T : IFloatingPointIeee754<T> 
		=> T.Exp(SampleLog(random, shape));

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample<T>(IRandom random, T shape, T scale) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(scale);
		MathArgumentException.ThrowIfNegativeOrZero(scale);

		return T.Exp(SampleLog(random, shape) + T.Log(scale));
	}

	/// <summary>Draws a sample in logarithmic coordinates.</summary>
	public static T SampleLog<T>(IRandom random, T shape) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);
		MathArgumentException.ThrowIfNotFinite(shape);
		MathArgumentException.ThrowIfNegativeOrZero(shape);

		return T.CreateSaturating(SampleLogCore(random, double.CreateChecked(shape)));
	}

	private static double SampleLogCore(IRandom random, double shape)
	{
		switch (shape)
		{
			case 1.0: return Math.Log(ExponentialSampler.Sample<double>(random));
			case < 1.0:
			{
				var u = UniformSampler.NextOpenUnit(random);
				return SampleLogCore(random, shape + 1.0) + Math.Log(u) / shape;
			}
		}

		var d = shape - 1.0 / 3.0;
		var c = (1.0 / 3.0) / Math.Sqrt(d);

		while (true)
		{
			var x = StandardNormalSampler.Sample(random);
			var t = c * x;

			if (t <= -1.0)
				continue;

			var logV = 3.0 * double.LogP1(t);
			var u = UniformSampler.NextOpenUnit(random);
			var x2 = x * x;

			if (u < 1.0 - 0.0331 * x2 * x2)
				return Math.Log(d) + logV;

			var correction = logV - double.ExpM1(logV);

			if (Math.Log(u) < 0.5 * x2 + d * correction)
				return Math.Log(d) + logV;
		}
	}
}
