using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Random.Abstractions;
using MathForge.Sampling;

namespace MathForge.Distributions.Univariate.Discrete.Poisson;

/// <summary>Generates random samples from a Poisson count with the specified expected value.</summary>
public static class PoissonSampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger, TReal>(IRandom random, TReal lambda)
		where TInteger : IBinaryInteger<TInteger>
		where TReal : IFloatingPointIeee754<TReal>
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNotFinite(lambda);
		MathArgumentException.ThrowIfNegative(lambda);

		if (lambda == TReal.Zero)
			return TInteger.Zero;

		var rate = double.CreateChecked(lambda);

		if (rate >= 9_007_199_254_740_992.0)
			throw new ArithmeticException("Lambda exceeds the sampler's numerical range.");

		var result = rate < 10.0
			? SampleKnuth(random, rate)
			: SamplePtrs(random, rate);

		return TInteger.CreateChecked(result);
	}

	private static double SampleKnuth(IRandom random, double lambda)
	{
		var limit = Math.Exp(-lambda);
		var product = 1.0;
		var k = 0;

		do
		{
			k++;

			product *= UniformSampler.NextOpenUnit(random);
		}
		while (product > limit);

		return k - 1;
	}

	private static double SamplePtrs(IRandom random, double lambda)
	{
		var sqrtLambda = Math.Sqrt(lambda);
		var logLambda = Math.Log(lambda);

		var b = 0.931 + 2.53 * sqrtLambda;
		var a = -0.059 + 0.02483 * b;

		var inverseAlpha = 1.1239 + 1.1328 / (b - 3.4);
		var vr = 0.9277 - 3.6224 / (b - 2.0);

		while (true)
		{
			var u = UniformSampler.NextOpenUnit(random) - 0.5;
			var v = UniformSampler.NextOpenUnit(random);
			var us = 0.5 - Math.Abs(u);
			var k = Math.Floor((2.0 * a / us + b) * u + lambda + 0.43);

			if (k < 0.0)
				continue;

			switch (us)
			{
				case >= 0.07 when v <= vr: return k;
				case < 0.013 when v > us: continue;
			}

			var left = Math.Log(v) + Math.Log(inverseAlpha) - Math.Log(a / (us * us) + b);
			var right = PoissonFunctions.LogProbabilityMass(k, lambda);

			if (left <= right)
				return k;
		}
	}
}
