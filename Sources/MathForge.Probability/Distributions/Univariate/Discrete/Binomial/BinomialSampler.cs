using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Distributions.Univariate.Continuous.Beta;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

/// <summary>Generates random samples from the success count in independent trials with a common success probability.</summary>
public static class BinomialSampler
{
	private const double InversionThreshold = 30.0;

	#region Sampling

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger, TReal>(IRandom random, TInteger trials, TReal probability)
		where TInteger : IBinaryInteger<TInteger>
		where TReal : IFloatingPointIeee754<TReal> 
		=> TInteger.CreateChecked(Sample(random, int.CreateChecked(trials), double.CreateChecked(probability)));

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static int Sample(IRandom random, int trials, double probability)
	{
		ArgumentNullException.ThrowIfNull(random);
		MathArgumentException.ThrowIfNegative(trials);

		MathArgumentException.ThrowIfNotProbability(probability);

		if (trials == 0 || probability == 0.0)
			return 0;

		if (probability == 1.0)
			return trials;

		// Reflection reduces the probability to [0, 0.5].
		if (probability > 0.5)
			return trials - SampleCore(random, trials, 1.0 - probability);
		
		return SampleCore(random, trials, probability);
	}

	private static int SampleCore(IRandom random, int n, double p)
	{
		var result = 0;

		while (n > 0)
		{
			switch (p)
			{
				case <= 0.0: return result;
				case >= 1.0: return result + n;
				case > 0.5: return result + n - SampleCore(random, n, 1.0 - p);
			}

			if (n * p < InversionThreshold)
				return result + SampleInversion(random, n, p);

			var a = n / 2 + 1;
			var b = n - a + 1;

			var y = BetaSampler.Sample<double>(random, a, b);

			if (y > p)
			{
				n = a - 1;
				p /= y;
			}
			else
			{
				result += a;
				n = b - 1;
				p = (p - y) / (1.0 - y);
			}

			p = Math.Clamp(p, 0.0, 1.0);
		}

		return result;
	}

	private static int SampleInversion(IRandom random, int n, double p)
	{
		var q = 1.0 - p;
		var mass = Math.Exp(n * double.LogP1(-p));
		var odds = p / q;

		var originalProbability = random.NextDouble();
		var u = originalProbability;
		var k = 0;

		while (u >= mass && k < n)
		{
			u -= mass;
			k++;
			mass *= ((n - k + 1.0) / k) * odds;

			if (mass == 0.0)
				return BinomialFunctions.Quantile(n, p, originalProbability);
		}

		return k;
	}

	#endregion
}
