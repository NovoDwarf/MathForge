using System.Numerics;
using MathForge.Distributions.Univariate.Continuous.Normal;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling;

namespace MathForge.Distributions.Univariate.Continuous.Gamma;

/// <summary>Generates random samples from the gamma distribution parameterized by shape and scale.</summary>
public static class GammaSampler<T> where T : IFloatingPointIeee754<T>
{
	private static readonly T SqueezeCoefficient = T.CreateChecked(0.0331);

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample(IRandom random, T shape)
		=> T.Exp(SampleLog(random, shape));

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample(IRandom random, T shape, T scale)
	{
		MathGuard.ThrowIfNotFinite(scale);
		MathGuard.ThrowIfNegativeOrZero(scale);

		return T.Exp(SampleLog(random, shape) + T.Log(scale));
	}

	/// <summary>Draws a sample in logarithmic coordinates.</summary>
	public static T SampleLog(IRandom random, T shape)
	{
		MathGuard.ThrowIfNull(random);
		MathGuard.ThrowIfNotFinite(shape);
		MathGuard.ThrowIfNegativeOrZero(shape);

		return SampleLogCore(random, shape);
	}

	private static T SampleLogCore(IRandom random, T shape)
	{
		switch (shape)
		{
			case var _ when NumericUtils.AreEqual(shape, T.One): return T.Log(ExponentialSampler.Sample<T>(random));
			case var _ when NumericUtils.LessThan(shape, T.One):
			{
				var u = UniformSampler.NextOpenUnit<T>(random);
				return SampleLogCore(random, shape + T.One) + T.Log(u) / shape;
			}
		}

		var d = shape - Fractions<T>.Third;
		var c = Fractions<T>.Third / T.Sqrt(d);

		while (true)
		{
			var x = StandardNormalSampler<T>.Sample(random);
			var t = c * x;

			if (NumericUtils.LessThanOrEqual(t, -T.One))
				continue;

			var logV = Numbers<T>.Three * T.LogP1(t);
			var u = UniformSampler.NextOpenUnit<T>(random);
			var x2 = x * x;

			if (NumericUtils.LessThan(u, T.One - SqueezeCoefficient * x2 * x2))
				return T.Log(d) + logV;

			var correction = logV - T.ExpM1(logV);

			if (NumericUtils.LessThan(T.Log(u), Fractions<T>.Half * x2 + d * correction))
				return T.Log(d) + logV;
		}
	}
}
